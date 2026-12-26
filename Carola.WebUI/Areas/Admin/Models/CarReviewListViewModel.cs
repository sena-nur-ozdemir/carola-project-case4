using Carola.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Models;

public class CarReviewListViewModel
{
    public int? CarId { get; set; }
    public List<SelectListItem> Cars { get; set; } = [];
    public List<CarReview> Reviews { get; set; } = [];
}
