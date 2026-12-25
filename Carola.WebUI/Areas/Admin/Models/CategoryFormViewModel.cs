
using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class CategoryFormViewModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Enter a category name.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "The category name must be between 2 and 100 characters.")]
        [Display(Name = "Category name")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        [RegularExpression(@"^(https?://[^\s]+|/(?!/)[a-zA-Z0-9_./%-]+)$",
    ErrorMessage = "Enter a valid image URL.")]
        [Display(Name = "Category image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
