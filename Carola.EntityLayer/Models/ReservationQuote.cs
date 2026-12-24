namespace Carola.EntityLayer.Models;

public sealed record ReservationQuote(int CarId, int BranchId, DateTime PickupDate,
    DateTime ReturnDate, int Days, decimal DailyPrice, decimal TotalPrice);
