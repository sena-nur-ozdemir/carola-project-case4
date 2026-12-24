namespace Carola.EntityLayer.Entities
{
    public class WhyChooseUs
    {
        public int WhyChooseUsId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string? IconClass { get; set; }
        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
