namespace Carola.EntityLayer.Entities
{
    public class SiteSetting
    {
        public int SiteSettingId { get; set; }

        public string SiteName { get; set; } = "Carola";
        public string? LogoUrl { get; set; }

        public string? FooterDescription { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? YoutubeUrl { get; set; }

        public string? CopyrightText { get; set; }
    }
}
