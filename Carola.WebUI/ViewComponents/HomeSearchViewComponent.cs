using Carola.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.ViewComponents;

public class HomeSearchViewComponent : ViewComponent
{
    private readonly IBranchService _service;
    public HomeSearchViewComponent(IBranchService service) => _service = service;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = await _service.TGetAllAsync();
        return View(items.Where(x => x.IsActive && x.Location.IsActive).OrderBy(x => x.Location.City).ThenBy(x => x.BranchName).ToList());
    }
}
