using System.ComponentModel.DataAnnotations;
using Carola.WebUI.Models;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class BrandFormViewModel : IValidatableObject
    {
        public int BrandId { get; set; }

        [Required(ErrorMessage = "Enter a brand name.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "The brand name must be between 2 and 100 characters.")]
        [Display(Name = "Brand name")]
        public string BrandName { get; set; } = string.Empty;

        [Display(Name = "Country")]
        public string? Country { get; set; }

        [Display(Name = "Logo URL")]
        public string? LogoUrl { get; set; }

        [Display(Name = "Featured brand")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrWhiteSpace(LogoUrl) && PublicImage.Url(LogoUrl) == null)
                yield return new ValidationResult("Enter a local image path starting with / or a valid HTTP or HTTPS URL.", [nameof(LogoUrl)]);
        }
    }
}
