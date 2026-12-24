using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Models;
using Carola.WebUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.Controllers;

public class CarsController : Controller
{
    private readonly ICarService _cars;
    private readonly IBrandService _brands;
    private readonly ICategoryService _categories;
    private readonly IBranchService _branches;

    public CarsController(ICarService cars, IBrandService brands,
        ICategoryService categories, IBranchService branches)
    {
        _cars = cars; _brands = brands; _categories = categories; _branches = branches;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarSearchQuery filter)
    {
        var model = new CarCatalogViewModel { Filter = filter };
        model.Brands = (await _brands.TGetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.BrandName).ToList();
        model.Categories = (await _categories.TGetAllAsync()).Where(x => x.IsActive).OrderBy(x => x.CategoryName).ToList();
        model.Branches = (await _branches.TGetAllAsync()).Where(x => x.IsActive && x.Location.IsActive).OrderBy(x => x.Location.City).ThenBy(x => x.BranchName).ToList();
        if (!ModelState.IsValid)
            model.Error = "Please enter valid filter values.";
        else
        {
            try { model.Result = await _cars.TSearchAsync(filter); }
            catch (InvalidOperationException ex) { model.Error = ex.Message; }
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, DateTime? pickupDate, DateTime? returnDate)
    {
        var car = await _cars.TGetPublicByIdAsync(id);
        if (car == null) return NotFound();
        ViewData["PickupDate"] = pickupDate?.ToString("yyyy-MM-dd");
        ViewData["ReturnDate"] = returnDate?.ToString("yyyy-MM-dd");
        return View(car);
    }
}
