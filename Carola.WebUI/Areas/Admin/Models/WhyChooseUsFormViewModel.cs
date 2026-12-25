using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class WhyChooseUsFormViewModel
    {
        public int WhyChooseUsId { get; set; }

        [Required(ErrorMessage = "Enter a title.")]
        [StringLength(150, ErrorMessage = "The title cannot exceed 150 characters.")]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter a description.")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Icon class")]
        public string? IconClass { get; set; }

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Display order must be zero or higher.")]
        [Display(Name = "Display order")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}