using Carola.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.ViewComponents;

public class FeaturedBrandsViewComponent : ViewComponent
{
    private readonly IBrandService _service;
    public FeaturedBrandsViewComponent(IBrandService service) => _service = service;

    public async Task<IViewComponentResult> InvokeAsync(bool compact = false)
    {
        var items = await _service.TGetAllAsync();
        var brands = items.Where(x => x.IsActive && x.IsFeatured).OrderBy(x => x.BrandName).ToList();
        return View(compact ? "Strip" : "Default", brands);
    }
}
