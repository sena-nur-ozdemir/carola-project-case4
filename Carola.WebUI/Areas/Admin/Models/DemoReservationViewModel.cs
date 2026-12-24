using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Models;

public sealed class DemoReservationViewModel
{
    [Range(1, int.MaxValue)] public int CarId { get; set; }
    [Required, DataType(DataType.Date)] public DateTime? PickupDate { get; set; } = DateTime.Today.AddDays(1);
    [Required, DataType(DataType.Date)] public DateTime? ReturnDate { get; set; } = DateTime.Today.AddDays(4);
    public List<SelectListItem> Cars { get; set; } = new();
}
