using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Policy = "AdminOnly"), AutoValidateAntiforgeryToken]
public class SiteSettingController : Controller
{
    private readonly ISiteSettingService _settings;

    public SiteSettingController(ISiteSettingService settings) => _settings = settings;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var item = await _settings.TGetCurrentAsync() ?? new SiteSetting();
        return View(new SiteSettingFormViewModel
        {
            SiteSettingId = item.SiteSettingId, SiteName = item.SiteName,
            LogoUrl = item.LogoUrl, FooterDescription = item.FooterDescription,
            CopyrightText = item.CopyrightText, Email = item.Email, Phone = item.Phone, Address = item.Address,
            InstagramUrl = item.InstagramUrl, FacebookUrl = item.FacebookUrl, YoutubeUrl = item.YoutubeUrl
        });
    }

    [HttpPost]
    public async Task<IActionResult> Index(SiteSettingFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);
        try
        {
            await _settings.TSaveAsync(form.ToEntity());
            TempData["SuccessMessage"] = "Site settings saved.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(form);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Reset(int id)
    {
        if (!ModelState.IsValid || id <= 0) return BadRequest();
        try
        {
            await _settings.TSaveAsync(new SiteSetting { SiteSettingId = id });
            TempData["SuccessMessage"] = "Default site settings restored.";
        }
        catch (InvalidOperationException ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
