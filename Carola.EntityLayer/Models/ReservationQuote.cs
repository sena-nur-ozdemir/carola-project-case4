namespace Carola.EntityLayer.Models;

public sealed record ReservationQuote(int CarId, int BranchId, DateTime PickupDate,
    DateTime ReturnDate, int Days, decimal DailyPrice, decimal TotalPrice)
{
    public int? AppliedCouponId { get; init; }
    public decimal? DiscountAmount { get; init; }
    public decimal OriginalTotal => TotalPrice + (DiscountAmount ?? 0m);
}
