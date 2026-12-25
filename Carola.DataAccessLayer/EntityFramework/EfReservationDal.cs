using System.Data;
using System.Security.Cryptography;
using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework;

public sealed class EfReservationDal : IReservationDal
{
    private readonly CarolaContext _context;
    private const decimal MaxMoney = 9999999999.99m;

    public EfReservationDal(CarolaContext context) => _context = context;

    private IQueryable<Car> AvailableCars() => _context.Cars.Where(c =>
        c.IsActive && !c.IsUnderMaintenance && c.Brand.IsActive &&
        c.Category.IsActive && c.Branch.IsActive && c.Branch.Location.IsActive);

    private Task<bool> HasOverlapAsync(int carId, DateTime pickup, DateTime dropoff, int excludeId = 0)
        => _context.Reservations.Overlapping(pickup, dropoff)
            .AnyAsync(r => r.CarId == carId && r.ReservationId != excludeId);

    public async Task<ReservationQuote> GetQuoteAsync(int carId, DateTime pickup, DateTime dropoff, CouponClaim? coupon = null)
    {
        var car = await AvailableCars().AsNoTracking().SingleOrDefaultAsync(c => c.CarId == carId)
            ?? throw new InvalidOperationException("This vehicle is not available.");
        if (await HasOverlapAsync(carId, pickup, dropoff))
            throw new InvalidOperationException("This vehicle is already reserved for those dates.");

        int days = (dropoff - pickup).Days;
        decimal total = car.DailyPrice * days;
        if (days < 1 || car.DailyPrice <= 0 || total > MaxMoney)
            throw new InvalidOperationException("The rental price or dates are invalid.");
        var quote = new ReservationQuote(carId, car.BranchId, pickup, dropoff, days, car.DailyPrice, total);
        if (coupon == null) return quote;

        var code = coupon.NormalizedCode;
        if (code.Length is < 1 or > 50) throw new InvalidOperationException(CouponClaim.Unavailable);
        var issuer = await _context.Reservations.AsNoTracking()
            .Include(r => r.Customer).Include(r => r.OfferCoupon)
            .SingleOrDefaultAsync(r => r.OfferCoupon != null && r.OfferCoupon.Code == code);
        if (issuer?.OfferCouponId is not int couponId) throw new InvalidOperationException(CouponClaim.Unavailable);
        bool used = await _context.Reservations.UsedCoupons().ContainsAsync(couponId);
        return coupon.Apply(quote, issuer, used, DateTime.UtcNow);
    }

    public async Task<int> CreatePendingAsync(ReservationRequest request)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            // Queue writers for the same car before checking even an empty booking range.
            await _context.Database.SqlQuery<int>(
                $"SELECT [CarId] AS [Value] FROM [Cars] WITH (UPDLOCK, HOLDLOCK) WHERE [CarId] = {request.CarId}")
                .SingleOrDefaultAsync();
            // Two bookings for different cars may still compete for one offer.
            if (request.ExpectedCouponId is int couponId)
            {
                await _context.Database.SqlQuery<int>(
                    $"SELECT [CouponId] AS [Value] FROM [Coupons] WITH (UPDLOCK, HOLDLOCK) WHERE [CouponId] = {couponId}")
                    .SingleOrDefaultAsync();
            }
            var quote = await GetQuoteAsync(request.CarId, request.PickupDate, request.ReturnDate, request.GetCouponClaim());
            request.CheckQuote(quote);
            var customer = new Customer
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                BirthDate = request.BirthDate,
                DriverLicenseIssueDate = request.DriverLicenseIssueDate,
                DriverLicenseClass = request.DriverLicenseClass
            };
            var reservation = new Reservation
            {
                CarId = quote.CarId,
                Customer = customer,
                PickupBranchId = quote.BranchId,
                ReturnBranchId = quote.BranchId,
                PickupDate = quote.PickupDate,
                ReturnDate = quote.ReturnDate,
                DailyPriceSnapshot = quote.DailyPrice,
                AppliedCouponId = quote.AppliedCouponId,
                DiscountAmount = quote.DiscountAmount,
                TotalPrice = quote.TotalPrice,
                Status = ReservationStatus.Pending
            };
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return reservation.ReservationId;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 }
            && request.ExpectedCouponId.HasValue)
        {
            throw new InvalidOperationException(CouponClaim.Unavailable, ex);
        }
        catch (Exception ex) when (IsConcurrencyConflict(ex))
        {
            throw new InvalidOperationException("Another reservation is being processed. Please check availability and try again.", ex);
        }
    }

    public async Task<ReservationPage> GetPageAsync(ReservationStatus? status, int page)
    {
        const int pageSize = 15;
        var query = _context.Reservations.AsNoTracking();
        if (status.HasValue) query = query.Where(r => r.Status == status.Value);
        int count = await query.CountAsync();
        page = Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(count / (double)pageSize)));
        var items = await query.Include(r => r.Customer).Include(r => r.OfferCoupon)
            .Include(r => r.Car).ThenInclude(c => c.Brand)
            .Include(r => r.PickupBranch).ThenInclude(b => b.Location)
            .Include(r => r.ReturnBranch).ThenInclude(b => b.Location)
            .OrderByDescending(r => r.CreatedDate).ThenByDescending(r => r.ReservationId)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var issued = items.Where(r => r.OfferCouponId.HasValue).Select(r => r.OfferCouponId!.Value).ToList();
        var used = issued.Count == 0 ? new List<int>() :
            await _context.Reservations.UsedCoupons().Where(id => issued.Contains(id)).ToListAsync();
        return new ReservationPage(items, count, page, pageSize) { UsedCouponIds = used.ToHashSet() };
    }

    public async Task ReviewAsync(int id, ReservationStatus expectedStatus, ReservationStatus target, string? note)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var r = await _context.Reservations.FromSql(
                $"SELECT * FROM [Reservations] WITH (UPDLOCK, HOLDLOCK) WHERE [ReservationId] = {id}")
                .SingleOrDefaultAsync()
                ?? throw new InvalidOperationException("Booking not found.");
            CheckTransition(r, expectedStatus, target);
            if (target == ReservationStatus.Approved)
            {
                var available = await AvailableCars().AnyAsync(c => c.CarId == r.CarId && c.BranchId == r.PickupBranchId);
                if (!available || await HasOverlapAsync(r.CarId, r.PickupDate, r.ReturnDate, r.ReservationId))
                    throw new InvalidOperationException("The car is no longer available or the dates overlap another booking.");
            }

            if (target == ReservationStatus.Cancelled && r.OfferCouponId.HasValue)
                await _context.Entry(r).Reference(x => x.OfferCoupon).LoadAsync();

            ApplyReview(r, target, note, DateTime.UtcNow);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (Exception ex) when (IsConcurrencyConflict(ex))
        {
            throw new InvalidOperationException("Another request is in progress. Refresh the page and try again.", ex);
        }
    }

    internal static void ApplyReview(Reservation r, ReservationStatus target, string? note, DateTime now)
    {
        if (target == ReservationStatus.Approved)
        {
            r.OfferCoupon = new Coupon
            {
                Code = "CAROLA-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(12)),
                DiscountPercent = 30m,
                ImageUrl = "/carola-offers/coupon-30.png",
                ValidFrom = now,
                ValidUntil = now.AddDays(30),
                IsActive = true,
                CreatedDate = now
            };
            r.OfferEmailStatus = OfferEmailStatus.Pending;
        }
        else if (target == ReservationStatus.Cancelled && r.OfferCoupon != null)
        {
            r.OfferCoupon.IsActive = false;
        }

        r.Status = target;
        r.AdminNote = note;
        r.ReviewedAt = now;
    }

    internal static void CheckTransition(Reservation r, ReservationStatus expectedStatus, ReservationStatus target)
    {
        if (r.Status != expectedStatus)
            throw new InvalidOperationException("This booking has changed. Refresh the page before reviewing it again.");

        bool allowed = r.Status switch
        {
            ReservationStatus.Pending => target is ReservationStatus.Approved or ReservationStatus.Rejected or ReservationStatus.Cancelled,
            ReservationStatus.Approved => target is ReservationStatus.Cancelled or ReservationStatus.Completed,
            _ => false
        };
        if (!allowed) throw new InvalidOperationException("This booking status change is not allowed.");
        if (target == ReservationStatus.Approved)
        {
            if (r.PickupDate.Date < DateTime.Today || r.ReturnDate.Date <= r.PickupDate.Date)
                throw new InvalidOperationException("You cannot approve a booking with invalid or past rental dates.");
            if (r.OfferCouponId.HasValue || r.OfferCoupon != null)
                throw new InvalidOperationException("This booking already has an offer coupon.");
        }
        if (target == ReservationStatus.Completed && r.ReturnDate.Date > DateTime.Today)
            throw new InvalidOperationException("You cannot complete a booking before the return date.");
        if (r.OfferEmailStatus == OfferEmailStatus.Sending &&
            r.OfferEmailLastAttemptAt > DateTime.UtcNow.AddMinutes(-10))
            throw new InvalidOperationException("The offer is being sent. Please wait and try again.");
    }

    public async Task<Reservation?> ClaimOfferAsync(int id, int expectedAttempts, bool allowPreviewRetry)
    {
        var now = DateTime.UtcNow;
        int claimed = await _context.Reservations
            .EligibleForOffer(id, expectedAttempts, allowPreviewRetry, now)
            .ExecuteUpdateAsync(set => set
                .SetProperty(r => r.OfferEmailStatus, OfferEmailStatus.Sending)
                .SetProperty(r => r.OfferEmailAttempts, r => r.OfferEmailAttempts + 1)
                .SetProperty(r => r.OfferEmailLastAttemptAt, (DateTime?)now)
                .SetProperty(r => r.OfferEmailError, (string?)null));
        if (claimed != 1) return null;
        return await _context.Reservations.AsNoTracking()
            .Include(r => r.Customer).Include(r => r.OfferCoupon)
            .Include(r => r.Car).ThenInclude(c => c.Brand)
            .Include(r => r.PickupBranch).ThenInclude(b => b.Location)
            .Include(r => r.ReturnBranch).ThenInclude(b => b.Location)
            .SingleOrDefaultAsync(r => r.ReservationId == id && r.Status == ReservationStatus.Approved &&
                r.OfferEmailStatus == OfferEmailStatus.Sending && r.OfferEmailAttempts == expectedAttempts + 1);
    }

    public async Task<bool> FinishOfferAsync(int id, int attempt, OfferEmailStatus status, string? error)
    {
        DateTime? sentAt = status == OfferEmailStatus.Sent ? DateTime.UtcNow : null;
        int updated = await _context.Reservations
            .Where(r => r.ReservationId == id && r.Status == ReservationStatus.Approved && r.OfferEmailAttempts == attempt &&
                        r.OfferEmailStatus == OfferEmailStatus.Sending)
            .ExecuteUpdateAsync(set => set
                .SetProperty(r => r.OfferEmailStatus, status)
                .SetProperty(r => r.OfferEmailSentAt, sentAt)
                .SetProperty(r => r.OfferEmailError, error));
        return updated == 1;
    }

    private static bool IsConcurrencyConflict(Exception ex)
    {
        for (Exception? current = ex; current != null; current = current.InnerException)
            if (current is SqlException sql && sql.Number is 1205 or 1222) return true;
        return false;
    }
}
