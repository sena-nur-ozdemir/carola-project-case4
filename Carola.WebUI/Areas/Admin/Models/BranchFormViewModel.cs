using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class BranchFormViewModel
    {
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Enter a branch name.")]
        [StringLength(150, MinimumLength = 2,
            ErrorMessage = "The branch name must be between 2 and 150 characters.")]
        [Display(Name = "Branch name")]
        public string BranchName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter the branch address.")]
        [StringLength(500)]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "Phone")]
        public string? Phone { get; set; }

        [StringLength(500)]
        [RegularExpression(@"^(https?://[^\s]+|/(?!/)[a-zA-Z0-9_./%-]+)$",
            ErrorMessage = "Enter a valid image URL.")]
        [Display(Name = "Branch image URL")]
        public string? ImageUrl { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Select a location.")]
        [Display(Name = "Location")]
        public int LocationId { get; set; }

        [Display(Name = "Airport branch")]
        public bool IsAirportBranch { get; set; }

        [Display(Name = "Feature on homepage")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> Locations { get; set; }
            = new List<SelectListItem>();
    }
}
