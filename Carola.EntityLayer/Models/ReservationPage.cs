using Carola.EntityLayer.Entities;

namespace Carola.EntityLayer.Models;

public sealed record ReservationPage(List<Reservation> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public HashSet<int> UsedCouponIds { get; init; } = [];
}
