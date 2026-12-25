using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.ViewComponents;

public class FooterViewComponent : ViewComponent
{
    private readonly ISiteSettingService _settings;

    public FooterViewComponent(ISiteSettingService settings)
    {
        _settings = settings;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await _settings.TGetCurrentAsync();
        return View(settings ?? new SiteSetting());
    }
}
