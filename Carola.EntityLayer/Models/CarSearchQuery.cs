namespace Carola.EntityLayer.Models;

public class CarSearchQuery
{
    public int? BrandId { get; set; }
    public int? CategoryId { get; set; }
    public int? BranchId { get; set; }
    public int? Seats { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public DateTime? PickupDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public int Page { get; set; } = 1;
}
