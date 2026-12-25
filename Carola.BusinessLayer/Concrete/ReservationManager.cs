using System.Net.Mail;
using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete;

public sealed class ReservationManager : IReservationService
{
    private readonly IReservationDal _dal;
    public ReservationManager(IReservationDal dal) => _dal = dal;

    private static (DateTime Pickup, DateTime Dropoff) ValidateDates(int carId, DateTime pickup, DateTime dropoff)
    {
        pickup = pickup.Date;
        dropoff = dropoff.Date;
        if (carId <= 0 || pickup < DateTime.Today || dropoff <= pickup)
            throw new InvalidOperationException("Select a valid vehicle and a return date after pickup.");
        return (pickup, dropoff);
    }

    public Task<ReservationQuote> TGetQuoteAsync(int carId, DateTime pickup, DateTime dropoff, CouponClaim? coupon = null)
    {
        var dates = ValidateDates(carId, pickup, dropoff);
        return _dal.GetQuoteAsync(carId, dates.Pickup, dates.Dropoff, coupon);
    }

    public Task<int> TCreatePendingAsync(ReservationRequest request)
    {
        var dates = ValidateDates(request.CarId, request.PickupDate, request.ReturnDate);
        var first = request.FirstName?.Trim() ?? "";
        var last = request.LastName?.Trim() ?? "";
        var email = request.Email?.Trim() ?? "";
        var phone = request.Phone?.Trim();
        var licenseClass = request.DriverLicenseClass?.Trim().ToUpperInvariant() ?? "";
        if (first.Length is < 1 or > 100 || last.Length is < 1 or > 100 ||
            licenseClass.Length is < 1 or > 40)
            throw new InvalidOperationException("The document details are incomplete. Read the identity document again.");
        if (email.Length > 254 || !MailAddress.TryCreate(email, out var parsed) ||
            !string.Equals(parsed.Address, email, StringComparison.OrdinalIgnoreCase) ||
            phone?.Length > 40)
            throw new InvalidOperationException("Please enter valid contact details.");
        if (request.BirthDate.Date >= DateTime.Today ||
            request.DriverLicenseIssueDate.Date < request.BirthDate.Date ||
            request.DriverLicenseIssueDate.Date > DateTime.Today ||
            request.BirthDate == default || request.DriverLicenseIssueDate == default)
            throw new InvalidOperationException("The document dates are invalid. Read the document again.");

        // Only validated data goes to DAL; price and status are never read from a request.
        return _dal.CreatePendingAsync(request with
        {
            PickupDate = dates.Pickup,
            ReturnDate = dates.Dropoff,
            FirstName = first,
            LastName = last,
            Email = email,
            Phone = phone,
            BirthDate = request.BirthDate.Date,
            DriverLicenseIssueDate = request.DriverLicenseIssueDate.Date,
            DriverLicenseClass = licenseClass
        });
    }

    public Task<ReservationPage> TGetPageAsync(ReservationStatus? status, int page)
    {
        if (status.HasValue && !Enum.IsDefined(status.Value))
            throw new InvalidOperationException("Invalid booking status.");
        return _dal.GetPageAsync(status, page);
    }

    public Task TReviewAsync(int id, ReservationStatus expectedStatus, ReservationStatus target, string? note)
    {
        note = note?.Trim();
        if (id <= 0 || !Enum.IsDefined(expectedStatus) || !Enum.IsDefined(target) || note?.Length > 500)
            throw new InvalidOperationException("Invalid booking or admin note.");
        if (target == ReservationStatus.Rejected && string.IsNullOrWhiteSpace(note))
            throw new InvalidOperationException("Enter a reason for rejecting this booking.");
        return _dal.ReviewAsync(id, expectedStatus, target, note);
    }
}
