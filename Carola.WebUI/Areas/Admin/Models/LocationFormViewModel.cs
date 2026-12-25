using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class LocationFormViewModel
    {
        public int LocationId { get; set; }

        [Required(ErrorMessage = "Enter a location name.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "The location name must be between 2 and 100 characters.")]
        [Display(Name = "Location name")]
        public string LocationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter a city.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "The city name must be between 2 and 100 characters.")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
