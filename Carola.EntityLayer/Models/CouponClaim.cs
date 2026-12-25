using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Enums;

namespace Carola.EntityLayer.Models;

// The email-only check is a price preview. The final claim always includes the OCR fields.
public sealed record CouponClaim(string Code, string Email, string? FirstName = null,
    string? LastName = null, DateTime? BirthDate = null)
{
    public const string Unavailable = "This coupon is unavailable for this booking. Check the code, email and driver details.";
    public string NormalizedCode => Code.Trim().ToUpperInvariant();

    public ReservationQuote Apply(ReservationQuote quote, Reservation? issuer, bool used, DateTime utcNow)
    {
        if (used || issuer?.OfferCoupon is not { } coupon ||
            issuer.Status is not (ReservationStatus.Approved or ReservationStatus.Completed) ||
            !coupon.IsValidAt(utcNow) || !Matches(coupon.Code, Code) ||
            !Matches(issuer.Customer.Email, Email) || quote.AppliedCouponId.HasValue)
            throw new InvalidOperationException(Unavailable);

        if ((FirstName != null || LastName != null || BirthDate != null) &&
            (!Matches(issuer.Customer.FirstName, FirstName) || !Matches(issuer.Customer.LastName, LastName) ||
             BirthDate == null || issuer.Customer.BirthDate?.Date != BirthDate.Value.Date))
            throw new InvalidOperationException(Unavailable);

        var discount = decimal.Round(quote.TotalPrice * coupon.DiscountPercent / 100m, 2, MidpointRounding.AwayFromZero);
        if (discount <= 0 || discount > quote.TotalPrice)
            throw new InvalidOperationException(Unavailable);

        return quote with
        {
            AppliedCouponId = coupon.CouponId,
            DiscountAmount = discount,
            TotalPrice = quote.TotalPrice - discount
        };
    }

    private static bool Matches(string original, string? value) => !string.IsNullOrWhiteSpace(value)
        && string.Equals(original.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase);
}
