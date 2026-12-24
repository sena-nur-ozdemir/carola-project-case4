using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LocationController : Controller
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var locations = await _locationService.TGetAllAsync();

            return View(locations
                .OrderBy(x => x.City)
                .ThenBy(x => x.LocationName)
                .ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new LocationFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            LocationFormViewModel model)
        {
            model.LocationId = 0;

            if (!ModelState.IsValid)
                return View("Form", model);

            var location = new Location
            {
                LocationName = model.LocationName,
                City = model.City
            };

            try
            {
                await _locationService.TInsertAsync(location);

                TempData["SuccessMessage"] =
                    "Lokasyon başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var location =
                await _locationService.TGetByIdAsync(id);

            if (location == null)
                return NotFound();

            var model = new LocationFormViewModel
            {
                LocationId = location.LocationId,
                LocationName = location.LocationName,
                City = location.City,
                IsActive = location.IsActive
            };

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, LocationFormViewModel model)
        {
            if (id <= 0)
                return BadRequest();

            model.LocationId = id;

            if (!ModelState.IsValid)
                return View("Form", model);

            var location = new Location
            {
                LocationId = id,
                LocationName = model.LocationName,
                City = model.City,
                IsActive = model.IsActive
            };

            try
            {
                await _locationService.TUpdateAsync(location);

                TempData["SuccessMessage"] =
                    "Lokasyon güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Form", model);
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
                await _locationService.TDeleteAsync(id);

                TempData["SuccessMessage"] =
                    "Lokasyon pasife alındı.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
