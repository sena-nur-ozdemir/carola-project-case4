using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Carola.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CarController : Controller
    {
        private readonly ICarService _carService;
        private readonly IBrandService _brandService;
        private readonly ICategoryService _categoryService;
        private readonly IBranchService _branchService;

        public CarController(
            ICarService carService,
            IBrandService brandService,
            ICategoryService categoryService,
            IBranchService branchService)
        {
            _carService = carService;
            _brandService = brandService;
            _categoryService = categoryService;
            _branchService = branchService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cars = await _carService.TGetAllAsync();

            return View(cars
                .OrderByDescending(x => x.CreatedDate)
                .ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CarFormViewModel();

            await LoadOptionsAsync(model);

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarFormViewModel form)
        {
            form.CarId = 0;
            form.IsActive = true;

            if (!ModelState.IsValid)
            {
                await LoadOptionsAsync(form);
                return View("Form", form);
            }

            try
            {
                var car = ToEntity(form);
                await _carService.TInsertAsync(car);

                TempData["SuccessMessage"] = "Car added.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadOptionsAsync(form);
                return View("Form", form);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _carService.TGetByIdAsync(id);

            if (car == null)
                return NotFound();

            var model = new CarFormViewModel
            {
                CarId = car.CarId,
                BrandId = car.BrandId,
                CategoryId = car.CategoryId,
                BranchId = car.BranchId,
                Model = car.Model,
                ModelYear = car.ModelYear,
                PlateNumber = car.PlateNumber,
                DailyPrice = car.DailyPrice,
                SeatCount = car.SeatCount,
                LuggageCapacity = car.LuggageCapacity,
                Mileage = car.Mileage,
                FuelType = car.FuelType,
                TransmissionType = car.TransmissionType,
                ImageUrl = car.ImageUrl,
                IsActive = car.IsActive,
                IsUnderMaintenance = car.IsUnderMaintenance
            };

            await LoadOptionsAsync(model);

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarFormViewModel form)
        {
            if (id <= 0)
                return BadRequest();

            form.CarId = id;

            if (!ModelState.IsValid)
            {
                await LoadOptionsAsync(form);
                return View("Form", form);
            }

            try
            {
                var car = ToEntity(form);
                await _carService.TUpdateAsync(car);

                TempData["SuccessMessage"] = "Car updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadOptionsAsync(form);
                return View("Form", form);
            }
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            if (id <= 0)
                return BadRequest();

            try
            {
                await _carService.TDeleteAsync(id);

                TempData["SuccessMessage"] =
                    "Car deactivated.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadOptionsAsync(
            CarFormViewModel model)
        {
            var brands = await _brandService.TGetAllAsync();
            var categories = await _categoryService.TGetAllAsync();
            var branches = await _branchService.TGetAllAsync();

            model.Brands = brands
                .Where(x => x.IsActive ||
                    (model.CarId > 0 && x.BrandId == model.BrandId))
                .OrderBy(x => x.BrandName)
                .Select(x => new SelectListItem
                {
                    Value = x.BrandId.ToString(),
                    Text = x.BrandName +
                        (x.IsActive ? "" : " (Inactive)")
                })
                .ToList();

            model.Categories = categories
                .Where(x => x.IsActive ||
                    (model.CarId > 0 && x.CategoryId == model.CategoryId))
                .OrderBy(x => x.CategoryName)
                .Select(x => new SelectListItem
                {
                    Value = x.CategoryId.ToString(),
                    Text = x.CategoryName +
                        (x.IsActive ? "" : " (Inactive)")
                })
                .ToList();

            model.Branches = branches
                .Where(x => x.IsActive ||
                    (model.CarId > 0 && x.BranchId == model.BranchId))
                .OrderBy(x => x.Location.City)
                .ThenBy(x => x.BranchName)
                .Select(x => new SelectListItem
                {
                    Value = x.BranchId.ToString(),
                    Text = x.Location.City + " - " +
                        EnglishDisplay.BranchName(x.BranchName) +
                        (x.IsActive ? "" : " (Inactive)")
                })
                .ToList();
        }

        private static Car ToEntity(CarFormViewModel model)
        {
            return new Car
            {
                CarId = model.CarId,
                BrandId = model.BrandId,
                CategoryId = model.CategoryId,
                BranchId = model.BranchId,
                Model = model.Model,
                ModelYear = model.ModelYear,
                PlateNumber = model.PlateNumber,
                DailyPrice = model.DailyPrice,
                SeatCount = model.SeatCount,
                LuggageCapacity = model.LuggageCapacity,
                Mileage = model.Mileage,
                FuelType = model.FuelType,
                TransmissionType = model.TransmissionType,
                ImageUrl = model.ImageUrl,
                IsActive = model.IsActive,
                IsUnderMaintenance = model.IsUnderMaintenance
            };
        }
    }
}