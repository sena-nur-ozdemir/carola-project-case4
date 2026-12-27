namespace Carola.EntityLayer.Models;

public sealed record ReservationQuote(int CarId, int BranchId, DateTime PickupDate,
    DateTime ReturnDate, int Days, decimal DailyPrice, decimal TotalPrice)
{
    public int? AppliedCouponId { get; init; }
    public decimal? DiscountAmount { get; init; }
    public decimal OriginalTotal => TotalPrice + (DiscountAmount ?? 0m);

    public static decimal CalculateTotal(decimal dailyPrice, int days)
    {
        decimal total = dailyPrice * days;
        if (days < 1 || dailyPrice <= 0 || total > 9999999999.99m)
            throw new InvalidOperationException("The rental price or dates are invalid.");
        return total;
    }
}
