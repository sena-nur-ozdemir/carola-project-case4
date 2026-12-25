using Carola.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Policy = "AdminOnly")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DashboardController : Controller
{
    private readonly IDashboardService _dashboard;
    private readonly IDemoContentService _demo;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IDashboardService dashboard, IDemoContentService demo,
        IWebHostEnvironment environment, ILogger<DashboardController> logger)
    {
        _dashboard = dashboard; _demo = demo; _environment = environment; _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["DemoEnabled"] = _environment.IsDevelopment();
        return View(await _dashboard.TGetSnapshotAsync(cancellationToken));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDemoContent(CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment()) return NotFound();
        try
        {
            var result = await _demo.TAddMissingAsync(cancellationToken);
            TempData["DashboardMessage"] = $"Demo data added. Cars: {result.CarsAdded}, brands: {result.BrandsAdded}, " +
                $"categories: {result.CategoriesAdded}, locations: {result.LocationsAdded}, branches: {result.BranchesAdded}, " +
                $"slides: {result.SlidersAdded}, benefits: {result.BenefitsAdded}. " +
                "Existing records and images were unchanged.";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning("Demo data provisioning failed: {Type}", ex.GetType().Name);
            TempData["DashboardError"] = "Unable to add demo data. Check the database connection and migration status.";
        }
        return RedirectToAction(nameof(Index));
    }
}
