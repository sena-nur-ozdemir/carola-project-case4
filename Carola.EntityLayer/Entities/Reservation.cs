using Carola.EntityLayer.Enums;

namespace Carola.EntityLayer.Entities
{
    public class Reservation
    {
        public int ReservationId { get; set; }

        // Kiralanacak araç
        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

        // Rezervasyonu yapan müşteri
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        // Teslim alma şubesi
        public int PickupBranchId { get; set; }
        public Branch PickupBranch { get; set; } = null!;

        // İade şubesi
        public int ReturnBranchId { get; set; }
        public Branch ReturnBranch { get; set; } = null!;

        // Kiralama tarihleri
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }

        // Ücret bilgileri
        public decimal DailyPriceSnapshot { get; set; }
        public decimal TotalPrice { get; set; }

        // Only set for a redeemed offer. TotalPrice is the final amount.
        public int? AppliedCouponId { get; set; }
        public Coupon? AppliedCoupon { get; set; }
        public decimal? DiscountAmount { get; set; }

        // Rezervasyon durumu
        public ReservationStatus Status { get; set; }
            = ReservationStatus.Pending;

        public string? AdminNote { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }

        public int? OfferCouponId { get; set; }
        public Coupon? OfferCoupon { get; set; }
        public OfferEmailStatus OfferEmailStatus { get; set; }
        public int OfferEmailAttempts { get; set; }
        public DateTime? OfferEmailLastAttemptAt { get; set; }
        public DateTime? OfferEmailSentAt { get; set; }
        public string? OfferEmailError { get; set; }
    }
}
