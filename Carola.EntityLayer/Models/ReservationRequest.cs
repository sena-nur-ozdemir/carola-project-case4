namespace Carola.EntityLayer.Models;

// Internal business command. Identity fields must originate from server-side OCR,
// never from a public form bound directly to this type.
public sealed record ReservationRequest(
    int CarId, DateTime PickupDate, DateTime ReturnDate,
    string FirstName, string LastName, string Email, string? Phone,
    DateTime BirthDate, DateTime DriverLicenseIssueDate, string DriverLicenseClass)
{
    public decimal? ExpectedDailyPrice { get; init; }
    public int? ExpectedBranchId { get; init; }
    public string? CouponCode { get; init; }
    public int? ExpectedCouponId { get; init; }
    public decimal? ExpectedDiscount { get; init; }

    public CouponClaim? GetCouponClaim() => string.IsNullOrWhiteSpace(CouponCode) ? null :
        new(CouponCode, Email, FirstName, LastName, BirthDate);

    public void CheckQuote(ReservationQuote quote)
    {
        if (ExpectedBranchId.HasValue && ExpectedBranchId != quote.BranchId)
            throw new InvalidOperationException("The pickup branch has changed. Review the new location before booking.");
        if (ExpectedDailyPrice.HasValue && ExpectedDailyPrice != quote.DailyPrice)
            throw new InvalidOperationException("The daily price has changed. Please review the updated quote and try again.");
        if (ExpectedCouponId != quote.AppliedCouponId || ExpectedDiscount != quote.DiscountAmount)
            throw new InvalidOperationException("The coupon or discount changed. Please review your booking again.");
    }
}
