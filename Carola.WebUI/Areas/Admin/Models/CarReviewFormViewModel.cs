using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Models;

public class CarReviewFormViewModel
{
    [Display(Name = "Car"), Range(1, int.MaxValue, ErrorMessage = "Select a car.")]
    public int CarId { get; set; }

    [Display(Name = "Reviewer name"), Required(ErrorMessage = "Enter a reviewer name."), StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Choose a rating between 1 and 5.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Enter a comment."), StringLength(1000, ErrorMessage = "Use up to 1,000 characters.")]
    public string Comment { get; set; } = string.Empty;

    public List<SelectListItem> Cars { get; set; } = [];
}
