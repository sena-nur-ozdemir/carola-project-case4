using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Area("Admin"), Authorize(Policy = "AdminOnly")]
public sealed class ReservationController : Controller
{
    private readonly IReservationService _reservations;
    private readonly ICarService _cars;
    private readonly IWebHostEnvironment _environment;
    private readonly IReservationOfferService _offers;
    private readonly ILogger<ReservationController> _logger;
    public ReservationController(IReservationService reservations, ICarService cars, IWebHostEnvironment environment,
        IReservationOfferService offers, ILogger<ReservationController> logger)
    {
        _reservations = reservations; _cars = cars; _environment = environment;
        _offers = offers; _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(ReservationStatus? status, int page = 1)
    {
        if (!ModelState.IsValid || (status.HasValue && !Enum.IsDefined(status.Value))) return BadRequest();
        return View(new ReservationIndexViewModel(await _reservations.TGetPageAsync(status, page), status, _environment.IsDevelopment(), _offers.IsLiveDelivery));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(int id, ReservationStatus target, string? note)
    {
        if (!ModelState.IsValid) return BadRequest();
        try
        {
            await _reservations.TReviewAsync(id, target, note);
            if (target == ReservationStatus.Approved)
            {
                // Approval and coupon have already been committed. Mail failure
                // must never roll back or silently undo that approved booking.
                TempData["SuccessMessage"] = "Rezervasyon onaylandı ve teklif kuponu oluşturuldu.";
                await DispatchOffer(id);
            }
            else TempData["SuccessMessage"] = "Rezervasyon durumu güncellendi.";
        }
        catch (InvalidOperationException ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RetryOffer(int id)
    {
        if (!ModelState.IsValid || id <= 0) return BadRequest();
        await DispatchOffer(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task DispatchOffer(int id)
    {
        try
        {
            var result = await _offers.TDispatchAsync(id);
            switch (result.Status)
            {
                case OfferEmailStatus.Sent:
                    TempData["OfferMessage"] = "Teklif e-postası posta sunucusuna iletildi.";
                    break;
                case OfferEmailStatus.Previewed:
                    TempData["OfferMessage"] = "Teklif e-postasının yerel önizlemesi oluşturuldu. Gerçek e-posta gönderilmedi.";
                    break;
                default:
                    TempData["ErrorMessage"] = result.Error ?? "Teklif gönderimi tamamlanamadı.";
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Offer status could not be confirmed for reservation {ReservationId}: {ErrorType}",
                id, ex.GetType().Name);
            TempData["ErrorMessage"] = "Teklif gönderim sonucu doğrulanamadı. Durumu kontrol edin; yeniden deneme çift e-posta oluşturabilir.";
        }
    }

    // Temporary development-only test harness. No real identity fields, no OCR bypass on public site.
    [HttpGet]
    public async Task<IActionResult> Demo()
    {
        if (!_environment.IsDevelopment()) return NotFound();
        var model = new DemoReservationViewModel();
        await LoadCars(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Demo(DemoReservationViewModel model)
    {
        if (!_environment.IsDevelopment()) return NotFound();
        if (ModelState.IsValid && model.PickupDate.HasValue && model.ReturnDate.HasValue)
        {
            try
            {
                int id = await _reservations.TCreatePendingAsync(new ReservationRequest(
                    model.CarId, model.PickupDate.Value, model.ReturnDate.Value,
                    "Demo", "Customer", "carola-demo@example.invalid", null,
                    new DateTime(1990, 1, 1), new DateTime(2015, 1, 1), "B"));
                TempData["SuccessMessage"] = $"Test rezervasyonu #{id} oluşturuldu. Durum: Onay Bekleniyor.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
        }
        await LoadCars(model);
        return View(model);
    }

    private async Task LoadCars(DemoReservationViewModel model)
    {
        model.Cars = (await _cars.TGetAllAsync())
            .Where(c => c.IsActive && !c.IsUnderMaintenance && c.Brand.IsActive && c.Category.IsActive &&
                        c.Branch.IsActive && c.Branch.Location.IsActive)
            .OrderBy(c => c.Brand.BrandName).ThenBy(c => c.Model)
            .Select(c => new SelectListItem($"{c.Brand.BrandName} {c.Model} — {c.Branch.BranchName}", c.CarId.ToString()))
            .ToList();
    }
}
