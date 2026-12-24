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
        => _context.Reservations.AnyAsync(r =>
            r.CarId == carId && r.ReservationId != excludeId &&
            (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved) &&
            r.PickupDate < dropoff && pickup < r.ReturnDate);

    public async Task<ReservationQuote> GetQuoteAsync(int carId, DateTime pickup, DateTime dropoff)
    {
        var car = await AvailableCars().AsNoTracking().SingleOrDefaultAsync(c => c.CarId == carId)
            ?? throw new InvalidOperationException("This vehicle is not available.");
        if (await HasOverlapAsync(carId, pickup, dropoff))
            throw new InvalidOperationException("This vehicle is already reserved for those dates.");

        int days = (dropoff - pickup).Days;
        decimal total = car.DailyPrice * days;
        if (days < 1 || car.DailyPrice <= 0 || total > MaxMoney)
            throw new InvalidOperationException("The rental price or dates are invalid.");
        return new ReservationQuote(carId, car.BranchId, pickup, dropoff, days, car.DailyPrice, total);
    }

    public async Task<int> CreatePendingAsync(ReservationRequest request)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var quote = await GetQuoteAsync(request.CarId, request.PickupDate, request.ReturnDate);
            if (request.ExpectedDailyPrice.HasValue && request.ExpectedDailyPrice.Value != quote.DailyPrice)
                throw new InvalidOperationException("The daily price has changed. Please review the updated quote and try again.");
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
                TotalPrice = quote.TotalPrice,
                Status = ReservationStatus.Pending
            };
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
            return reservation.ReservationId;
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
        return new ReservationPage(items, count, page, pageSize);
    }

    public async Task ReviewAsync(int id, ReservationStatus target, string? note)
    {
        await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var r = await _context.Reservations.SingleOrDefaultAsync(x => x.ReservationId == id)
                ?? throw new InvalidOperationException("Rezervasyon bulunamadı.");

            bool allowed = r.Status switch
            {
                ReservationStatus.Pending => target is ReservationStatus.Approved or ReservationStatus.Rejected or ReservationStatus.Cancelled,
                ReservationStatus.Approved => target is ReservationStatus.Cancelled or ReservationStatus.Completed,
                _ => false
            };
            if (!allowed) throw new InvalidOperationException("Bu durum değişikliği yapılamaz.");
            if (target == ReservationStatus.Approved)
            {
                if (r.PickupDate.Date < DateTime.Today)
                    throw new InvalidOperationException("Geçmiş tarihli rezervasyon onaylanamaz.");
                var available = await AvailableCars().AnyAsync(c => c.CarId == r.CarId && c.BranchId == r.PickupBranchId);
                if (!available || await HasOverlapAsync(r.CarId, r.PickupDate, r.ReturnDate, r.ReservationId))
                    throw new InvalidOperationException("Araç artık uygun değil veya tarihler çakışıyor.");
            }
            if (target == ReservationStatus.Completed && r.ReturnDate.Date > DateTime.Today)
                throw new InvalidOperationException("İade tarihi gelmeden rezervasyon tamamlanamaz.");

            if (r.OfferEmailStatus == OfferEmailStatus.Sending &&
                r.OfferEmailLastAttemptAt > DateTime.UtcNow.AddMinutes(-10))
                throw new InvalidOperationException("Teklif gönderiliyor. Biraz bekleyip tekrar deneyin.");

            if (target == ReservationStatus.Approved)
            {
                var now = DateTime.UtcNow;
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
            else if (target == ReservationStatus.Cancelled && r.OfferCouponId.HasValue)
            {
                var coupon = await _context.Coupons.SingleOrDefaultAsync(c => c.CouponId == r.OfferCouponId.Value);
                if (coupon != null) coupon.IsActive = false;
            }

            r.Status = target;
            r.AdminNote = note;
            r.ReviewedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (Exception ex) when (IsConcurrencyConflict(ex))
        {
            throw new InvalidOperationException("Başka bir işlem yürütülüyor. Sayfayı yenileyip tekrar deneyin.", ex);
        }
    }

    public async Task<Reservation?> ClaimOfferAsync(int id, bool allowPreviewRetry)
    {
        var now = DateTime.UtcNow;
        var staleBefore = now.AddMinutes(-10);
        int claimed = await _context.Reservations
            .Where(r => r.ReservationId == id && r.Status == ReservationStatus.Approved &&
                r.OfferCouponId != null && r.OfferCoupon!.IsActive && r.OfferCoupon.ValidUntil > now &&
                (r.OfferEmailStatus == OfferEmailStatus.Pending ||
                 r.OfferEmailStatus == OfferEmailStatus.Failed ||
                 (allowPreviewRetry && r.OfferEmailStatus == OfferEmailStatus.Previewed) ||
                 (r.OfferEmailStatus == OfferEmailStatus.Sending &&
                  r.OfferEmailLastAttemptAt < staleBefore)))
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
            .SingleAsync(r => r.ReservationId == id);
    }

    public async Task<bool> FinishOfferAsync(int id, int attempt, OfferEmailStatus status, string? error)
    {
        DateTime? sentAt = status == OfferEmailStatus.Sent ? DateTime.UtcNow : null;
        int updated = await _context.Reservations
            .Where(r => r.ReservationId == id && r.OfferEmailAttempts == attempt &&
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
