using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Policy = "AdminOnly"), AutoValidateAntiforgeryToken]
public class CarReviewController : Controller
{
    private readonly ICarReviewService _reviews;
    private readonly ICarService _cars;

    public CarReviewController(ICarReviewService reviews, ICarService cars)
    {
        _reviews = reviews;
        _cars = cars;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? carId)
    {
        if (!ModelState.IsValid) return BadRequest();
        return View(new CarReviewListViewModel
        {
            CarId = carId,
            Cars = await CarOptionsAsync(),
            Reviews = await _reviews.TGetForAdminAsync(carId)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(int carId = 0) =>
        View("Form", new CarReviewFormViewModel { CarId = carId, Cars = await CarOptionsAsync() });

    [HttpPost]
    public Task<IActionResult> Create(CarReviewFormViewModel form) => SaveAsync(form, 0);

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id)
    {
        var review = await _reviews.TGetByIdAsync(id);
        if (review == null) return NotFound();

        return View("Form", new CarReviewFormViewModel
        {
            CarId = review.CarId,
            CustomerName = review.CustomerName,
            Rating = review.Rating,
            Comment = review.Comment,
            Cars = await CarOptionsAsync()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromRoute] int id, CarReviewFormViewModel form)
    {
        if (id <= 0) return BadRequest();
        return await SaveAsync(form, id);
    }

    [HttpPost]
    public async Task<IActionResult> SetApproval([FromRoute] int id, bool? approved, int? carId)
    {
        if (!ModelState.IsValid || !approved.HasValue) return BadRequest();
        if (!await _reviews.TSetApprovalAsync(id, approved.Value)) return NotFound();
        TempData["SuccessMessage"] = approved.Value ? "Review published." : "Review unpublished.";
        return RedirectToAction(nameof(Index), new { carId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete([FromRoute] int id, int? carId)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (await _reviews.TDeleteDraftAsync(id))
            TempData["SuccessMessage"] = "Draft deleted.";
        else
            TempData["ErrorMessage"] = "Only an existing draft can be deleted. Refresh the list and try again.";
        return RedirectToAction(nameof(Index), new { carId });
    }

    private async Task<IActionResult> SaveAsync(CarReviewFormViewModel form, int id)
    {
        if (ModelState.IsValid)
        {
            var review = new CarReview
            {
                CarReviewId = id, CarId = form.CarId, CustomerName = form.CustomerName,
                Rating = form.Rating, Comment = form.Comment
            };
            try
            {
                if (id == 0)
                    await _reviews.TInsertAsync(review);
                else
                    await _reviews.TUpdateAsync(review);

                TempData["SuccessMessage"] = "Draft saved. Publish it when you are ready.";
                return RedirectToAction(nameof(Index), new { form.CarId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        form.Cars = await CarOptionsAsync();
        return View("Form", form);
    }

    private async Task<List<SelectListItem>> CarOptionsAsync() =>
        (await _cars.TGetAllAsync()).OrderBy(car => car.Brand.BrandName).ThenBy(car => car.Model)
            .Select(car => new SelectListItem($"{car.Brand.BrandName} {car.Model} · {car.PlateNumber}", car.CarId.ToString()))
            .ToList();
}
