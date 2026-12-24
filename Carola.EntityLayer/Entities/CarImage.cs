namespace Carola.EntityLayer.Entities
{
    public class CarImage
    {
        public int CarImageId { get; set; }

        public int CarId { get; set; }
        public Car Car { get; set; } = null!;

        public string ImageUrl { get; set; } = string.Empty;
        public string? AltText { get; set; }

        public int DisplayOrder { get; set; }
    }
}
