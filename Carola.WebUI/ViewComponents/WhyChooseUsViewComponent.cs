using Carola.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.ViewComponents;

public class WhyChooseUsViewComponent : ViewComponent
{
    private readonly IWhyChooseUsService _service;
    public WhyChooseUsViewComponent(IWhyChooseUsService service) => _service = service;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = await _service.TGetAllAsync();
        return View(items.Where(x => x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.WhyChooseUsId).ToList());
    }
}
