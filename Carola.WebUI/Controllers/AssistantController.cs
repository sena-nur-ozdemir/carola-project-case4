using System.Security.Cryptography;
using System.Text.Json;
using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Models;
using Carola.WebUI.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Carola.WebUI.Controllers;

public class AssistantController : Controller
{
    private readonly IAssistantService _assistant;
    private readonly ITimeLimitedDataProtector _preferences;

    public AssistantController(IAssistantService assistant, IDataProtectionProvider protection)
    {
        _assistant = assistant;
        _preferences = protection.CreateProtector("Carola.Assistant.Filters.v1").ToTimeLimitedDataProtector();
    }

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("assistant")]
    [RequestSizeLimit(8192)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Ask([FromForm] string message, [FromForm] string? context, CancellationToken token)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(message) || message.Length > 400)
            return BadRequest(new { error = "Enter a rental question of up to 400 characters." });
        try
        {
            var filters = string.IsNullOrEmpty(context) ? new AssistantPreferences() :
                JsonSerializer.Deserialize<AssistantPreferences>(_preferences.Unprotect(context))!;
            var answer = await _assistant.TAskAsync(message, filters, token);
            var pickupDate = filters.Pickup?.ToString("yyyy-MM-dd");
            var returnDate = filters.Return?.ToString("yyyy-MM-dd");
            return Json(new
            {
                answer.Message,
                context = _preferences.Protect(JsonSerializer.Serialize(filters), TimeSpan.FromMinutes(30)),
                cards = answer.Cars.Select(car => new
                {
                    name = $"{car.Brand.BrandName} {car.Model}",
                    image = PublicImage.Url(car.ImageUrl),
                    branch = $"{EnglishDisplay.BranchName(car.Branch.BranchName)}, {car.Branch.Location.City}",
                    fuel = PublicImage.Fuel(car.FuelType),
                    transmission = PublicImage.Transmission(car.TransmissionType),
                    seats = car.SeatCount, daily = car.DailyPrice, days = filters.Days,
                    total = filters.Days is int days ? ReservationQuote.CalculateTotal(car.DailyPrice, days) : (decimal?)null,
                    details = Url.Action("Details", "Cars", new { id = car.CarId, pickupDate, returnDate }),
                    booking = Url.Action("Index", "Booking", new { car.CarId, pickupDate, returnDate })
                }).ToList()
            });
        }
        catch (CryptographicException)
        {
            return BadRequest(new { error = "Your filters have expired. Start a new chat." });
        }
        catch (AssistantInputException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException)
        {
            return BadRequest(new { error = "I couldn't verify the rental details. Please review your filters." });
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException)
        {
            return StatusCode(503, new { error = "The local AI service is unavailable. Please try again or browse the fleet." });
        }
    }
}
