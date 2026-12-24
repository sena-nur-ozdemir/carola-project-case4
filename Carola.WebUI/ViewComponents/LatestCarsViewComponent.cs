using Carola.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using Carola.EntityLayer.Models;
namespace Carola.WebUI.ViewComponents;

public class LatestCarsViewComponent : ViewComponent
{
    private readonly ICarService _service;
    public LatestCarsViewComponent(ICarService service) => _service = service;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var result = await _service.TSearchAsync(new CarSearchQuery());
        return View(result.Cars);
    }
}
