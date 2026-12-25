using System.Security.Cryptography;
using Carola.BusinessLayer.Abstract;
using Carola.BusinessLayer.Concrete;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;
using Carola.WebUI.Models;
using Carola.WebUI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Carola.WebUI.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class BookingController : Controller
{
    private readonly ICarService _cars;
    private readonly IReservationService _reservations;
    private readonly IDriverLicenseOcrService _ocr;
    private readonly BookingReviewStore _store;
    private const string OwnerCookie = "Carola.Booking";

    public BookingController(ICarService cars, IReservationService reservations,
        IDriverLicenseOcrService ocr, BookingReviewStore store)
    {
        _cars = cars; _reservations = reservations; _ocr = ocr; _store = store;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int carId, DateTime? pickupDate, DateTime? returnDate)
    {
        var model = new BookingViewModel
        {
            CarId = carId,
            PickupDate = pickupDate?.Date ?? DateTime.Today.AddDays(1),
            ReturnDate = returnDate?.Date ?? (pickupDate?.Date == DateTime.MaxValue.Date ? DateTime.MaxValue.Date : (pickupDate?.Date ?? DateTime.Today.AddDays(1)).AddDays(1))
        };
        if (!ModelState.IsValid) return BadRequest("Invalid rental dates.");
        if (!await LoadCarAndQuote(model)) return NotFound();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("booking-coupon")]
    [RequestSizeLimit(8192)]
    public async Task<IActionResult> PreviewCoupon([FromForm] BookingViewModel model)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.CouponCode) ||
            model.PickupDate is not DateTime pickup || model.ReturnDate is not DateTime dropoff)
            return BadRequest();
        try
        {
            var quote = await _reservations.TGetQuoteAsync(model.CarId, pickup, dropoff,
                new CouponClaim(model.CouponCode, model.Email));
            return Json(new { quote.DailyPrice, quote.OriginalTotal, quote.DiscountAmount, quote.TotalPrice });
        }
        catch (InvalidOperationException)
        {
            return BadRequest();
        }
    }

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("booking-ocr")]
    [RequestSizeLimit(11 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 5 * 1024 * 1024 + 65536, MemoryBufferThreshold = 6 * 1024 * 1024)]
    public async Task<IActionResult> ReadDocument(BookingViewModel model, CancellationToken cancellationToken)
    {
        if (!await LoadCarAndQuote(model)) return NotFound();
        if (!model.Consent) ModelState.AddModelError(nameof(model.Consent), "Please confirm that you agree to document processing.");
        var file = model.LicenseImage;
        if (file == null || file.Length <= 0 || file.Length > DriverLicenseImageValidator.MaxBytes)
            ModelState.AddModelError(nameof(model.LicenseImage), "Choose a PNG or JPEG image of up to 5 MB.");
        var supporting = model.SupportingLicenseImage;
        if (supporting != null && (supporting.Length <= 0 || supporting.Length > DriverLicenseImageValidator.MaxBytes))
            ModelState.AddModelError(nameof(model.SupportingLicenseImage), "Choose a PNG or JPEG image of up to 5 MB.");
        if (!ModelState.IsValid || model.Quote == null) return View("Index", model);
        try
        {
            byte[] bytes = new byte[(int)model.LicenseImage!.Length];
            byte[]? licenceBytes = null;
            DriverLicenseReadResult identity;
            try
            {
                await using var source = model.LicenseImage.OpenReadStream();
                await source.ReadExactlyAsync(bytes.AsMemory(), cancellationToken);
                if (supporting == null)
                    identity = await _ocr.ReadAsync(bytes, cancellationToken);
                else
                {
                    licenceBytes = new byte[(int)supporting.Length];
                    await using var licenceSource = supporting.OpenReadStream();
                    await licenceSource.ReadExactlyAsync(licenceBytes, cancellationToken);
                    identity = await _ocr.ReadWithIdentityAsync(bytes, licenceBytes, cancellationToken);
                }
            }
            finally
            {
                CryptographicOperations.ZeroMemory(bytes);
                if (licenceBytes != null) CryptographicOperations.ZeroMemory(licenceBytes);
            }

            var quote = model.Quote;
            var request = new ReservationRequest(model.CarId, quote.PickupDate, quote.ReturnDate,
                identity.FirstName, identity.LastName, model.Email, model.Phone,
                identity.BirthDate, identity.DriverLicenseIssueDate, identity.DriverLicenseClass)
            { CouponCode = model.CouponCode };
            if (request.GetCouponClaim() is { } claim)
            {
                var updated = await _reservations.TGetQuoteAsync(request.CarId, request.PickupDate, request.ReturnDate, claim);
                if (updated.BranchId != quote.BranchId)
                    throw new InvalidOperationException("The pickup branch has changed. Refresh the page and try again.");
                quote = updated;
            }
            request = request with
            {
                ExpectedDailyPrice = quote.DailyPrice, ExpectedBranchId = quote.BranchId,
                ExpectedCouponId = quote.AppliedCouponId, ExpectedDiscount = quote.DiscountAmount
            };
            string owner = Request.Cookies[OwnerCookie] is { Length: 64 } cookie ? cookie : BookingReviewStore.NewToken();
            Response.Cookies.Append(OwnerCookie, owner, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                IsEssential = true,
                MaxAge = TimeSpan.FromMinutes(20),
                Path = "/Booking"
            });
            string token = _store.Create(new BookingReviewEntry(owner, request, quote.DailyPrice));
            return View("Review", new BookingReviewViewModel(token, model.Car, quote, identity, model.Email, model.Phone));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Index", model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(string? ticket)
    {
        var owner = Request.Cookies[OwnerCookie];
        var entry = string.IsNullOrEmpty(ticket) || string.IsNullOrEmpty(owner) ? null : _store.Take(ticket, owner);
        if (entry == null)
        {
            TempData["BookingError"] = "Your review has expired or has already been submitted. Please start again.";
            return RedirectToAction("Index", "Cars");
        }
        try
        {
            int id = await _reservations.TCreatePendingAsync(entry.Request);
            TempData["ReservationReference"] = id;
            return RedirectToAction(nameof(Success));
        }
        catch (InvalidOperationException ex)
        {
            TempData["BookingError"] = ex.Message;
            return RedirectToAction(nameof(Index), new
            {
                carId = entry.Request.CarId,
                pickupDate = entry.Request.PickupDate.ToString("yyyy-MM-dd"),
                returnDate = entry.Request.ReturnDate.ToString("yyyy-MM-dd")
            });
        }
    }

    [HttpGet]
    public IActionResult Success()
    {
        if (TempData["ReservationReference"] is not int id) return RedirectToAction("Index", "Cars");
        return View(model: id);
    }

    private async Task<bool> LoadCarAndQuote(BookingViewModel model)
    {
        var car = await _cars.TGetPublicByIdAsync(model.CarId);
        if (car == null) return false;
        model.Car = car;
        model.Quote = null;
        if (!model.PickupDate.HasValue || !model.ReturnDate.HasValue)
        {
            model.QuoteError = "Choose both rental dates.";
            return true;
        }
        try
        {
            var quote = await _reservations.TGetQuoteAsync(model.CarId, model.PickupDate.Value, model.ReturnDate.Value);
            if (quote.BranchId != car.BranchId)
                model.QuoteError = "The pickup branch has changed. Refresh the page to review the new location.";
            else
                model.Quote = quote;
        }
        catch (InvalidOperationException ex) { model.QuoteError = ex.Message; }
        return true;
    }
}
