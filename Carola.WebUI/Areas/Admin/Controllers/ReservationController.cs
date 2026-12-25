using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;
using Carola.WebUI.Areas.Admin.Models;
using Carola.WebUI.Models;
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
    public async Task<IActionResult> Review(int id, ReservationStatus expectedStatus, ReservationStatus target, string? note)
    {
        if (!ModelState.IsValid) return BadRequest();
        try
        {
            await _reservations.TReviewAsync(id, expectedStatus, target, note);
            if (target == ReservationStatus.Approved)
            {
                // Approval and coupon have already been committed. Mail failure
                // must never roll back or silently undo that approved booking.
                TempData["SuccessMessage"] = "Booking approved. A coupon was created for the next rental.";
                await DispatchOffer(id, 0);
            }
            else TempData["SuccessMessage"] = "Booking status updated.";
        }
        catch (InvalidOperationException ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RetryOffer(int id, int? expectedAttempts)
    {
        if (!ModelState.IsValid || id <= 0 || expectedAttempts is null or < 0) return BadRequest();
        await DispatchOffer(id, expectedAttempts.Value);
        return RedirectToAction(nameof(Index));
    }

    private async Task DispatchOffer(int id, int expectedAttempts)
    {
        try
        {
            var result = await _offers.TDispatchAsync(id, expectedAttempts);
            switch (result.Status)
            {
                case OfferEmailStatus.Sent:
                    TempData["OfferMessage"] = "The mail server accepted the offer email.";
                    break;
                case OfferEmailStatus.Previewed:
                    TempData["OfferMessage"] = "Local preview created. No email was sent.";
                    break;
                default:
                    TempData["ErrorMessage"] = result.Error ?? "Unable to send the offer.";
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Offer status could not be confirmed for reservation {ReservationId}: {ErrorType}",
                id, ex.GetType().Name);
            TempData["ErrorMessage"] = "Unable to confirm delivery. Check the status before retrying to avoid duplicate emails.";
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
                TempData["SuccessMessage"] = $"Test booking #{id} created. Status: Pending Approval.";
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
            .Select(c => new SelectListItem($"{c.Brand.BrandName} {c.Model} — {EnglishDisplay.BranchName(c.Branch.BranchName)}", c.CarId.ToString()))
            .ToList();
    }
}
