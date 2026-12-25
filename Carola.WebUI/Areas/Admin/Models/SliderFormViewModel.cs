using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class SliderFormViewModel
    {
        public int SliderId { get; set; }

        [Required(ErrorMessage = "Enter a title.")]
        [StringLength(150, ErrorMessage = "The title cannot exceed 150 characters.")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Enter an image URL.")]
        [StringLength(500, ErrorMessage = "The image URL cannot exceed 500 characters.")]
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; } = string.Empty;

        [Display(Name = "Button text")]
        public string? ButtonText { get; set; }

        [Display(Name = "Button URL")]
        public string? ButtonUrl { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Display order must be zero or higher.")]
        [Display(Name = "Display order")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}