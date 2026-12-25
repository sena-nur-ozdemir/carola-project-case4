using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Enums;

namespace Carola.DataAccessLayer.EntityFramework;

internal static class ReservationQueries
{
    // Listing eligibility is independent of the requested rental dates.
    internal static IQueryable<Car> ListedForRental(this IQueryable<Car> cars) =>
        cars.Where(c => c.IsActive && !c.IsUnderMaintenance &&
            c.Brand.IsActive && c.Category.IsActive && c.Branch.IsActive && c.Branch.Location.IsActive);

    // Keep this predicate aligned with the filtered unique index in CarolaContext.
    internal static IQueryable<int> UsedCoupons(this IQueryable<Reservation> bookings) =>
        bookings.Where(r => r.AppliedCouponId != null &&
            (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved ||
             r.Status == ReservationStatus.Completed)).Select(r => r.AppliedCouponId!.Value);

    // A car can be picked up on another rental's return date.
    internal static IQueryable<Reservation> Overlapping(this IQueryable<Reservation> bookings,
        DateTime pickup, DateTime dropoff) =>
        bookings.Where(r => (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved)
            && r.PickupDate < dropoff && pickup < r.ReturnDate);

    internal static IQueryable<Reservation> EligibleForOffer(this IQueryable<Reservation> bookings,
        int id, int expectedAttempts, bool allowPreviewRetry, DateTime now)
    {
        var staleBefore = now.AddMinutes(-10);
        var used = bookings.UsedCoupons();
        return bookings.Where(r => r.ReservationId == id && r.Status == ReservationStatus.Approved &&
            r.OfferEmailAttempts == expectedAttempts && r.OfferEmailSentAt == null &&
            r.OfferCouponId != null && r.OfferCoupon!.IsActive &&
            !used.Contains(r.OfferCouponId.Value) &&
            r.OfferCoupon.ValidFrom <= now && now < r.OfferCoupon.ValidUntil &&
            r.OfferCoupon.DiscountPercent > 0 && r.OfferCoupon.DiscountPercent <= 100 &&
            !string.IsNullOrWhiteSpace(r.OfferCoupon.Code) &&
            (r.OfferEmailStatus == OfferEmailStatus.Pending ||
             r.OfferEmailStatus == OfferEmailStatus.Failed ||
             (allowPreviewRetry && r.OfferEmailStatus == OfferEmailStatus.Previewed) ||
             (r.OfferEmailStatus == OfferEmailStatus.Sending && r.OfferEmailLastAttemptAt <= staleBefore)));
    }
}
