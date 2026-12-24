namespace Carola.EntityLayer.Entities
{
    public class CarReview
    {
        public int CarReviewId { get; set; }

        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

        public string CustomerName { get; set; } = string.Empty;
        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public bool IsApproved { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
