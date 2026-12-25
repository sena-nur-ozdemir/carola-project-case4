using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class BrandFormViewModel
    {
        public int BrandId { get; set; }

        [Required(ErrorMessage = "Enter a brand name.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "The brand name must be between 2 and 100 characters.")]
        [Display(Name = "Brand name")]
        public string BrandName { get; set; } = string.Empty;

        [Display(Name = "Country")]
        public string? Country { get; set; }

        [Url(ErrorMessage = "Enter a valid URL.")]
        [Display(Name = "Logo URL")]
        public string? LogoUrl { get; set; }

        [Display(Name = "Featured brand")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
