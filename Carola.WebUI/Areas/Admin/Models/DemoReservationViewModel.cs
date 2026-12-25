using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Models;

public sealed class DemoReservationViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a car.")] public int CarId { get; set; }
    [Required(ErrorMessage = "Select a pickup date."), DataType(DataType.Date)] public DateTime? PickupDate { get; set; } = DateTime.Today.AddDays(1);
    [Required(ErrorMessage = "Select a return date."), DataType(DataType.Date)] public DateTime? ReturnDate { get; set; } = DateTime.Today.AddDays(4);
    public List<SelectListItem> Cars { get; set; } = new();
}
