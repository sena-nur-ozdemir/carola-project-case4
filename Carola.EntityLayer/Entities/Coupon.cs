namespace Carola.EntityLayer.Entities
{
    public class Coupon
    {
        public int CouponId { get; set; }

        public string Code { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime ValidFrom { get; set; }
        public DateTime ValidUntil { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public bool IsValidAt(DateTime utcNow) =>
            IsActive && ValidFrom <= utcNow && utcNow < ValidUntil &&
            DiscountPercent is > 0 and <= 100 && !string.IsNullOrWhiteSpace(Code);
    }
}
