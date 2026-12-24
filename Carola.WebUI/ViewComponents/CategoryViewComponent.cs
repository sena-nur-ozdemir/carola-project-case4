using Carola.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.ViewComponents;

public class CategoryViewComponent : ViewComponent
{
    private readonly ICategoryService _service;
    public CategoryViewComponent(ICategoryService service) => _service = service;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = await _service.TGetAllAsync();
        return View(items.Where(x => x.IsActive).OrderBy(x => x.CategoryName).ToList());
    }
}
