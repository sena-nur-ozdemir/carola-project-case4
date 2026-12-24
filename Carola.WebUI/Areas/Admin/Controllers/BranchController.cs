using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BranchController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly ILocationService _locationService;

        public BranchController(
            IBranchService branchService,
            ILocationService locationService)
        {
            _branchService = branchService;
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var branches = await _branchService.TGetAllAsync();

            return View(branches
                .OrderBy(x => x.Location.City)
                .ThenBy(x => x.BranchName)
                .ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new BranchFormViewModel();

            await LoadLocationsAsync(model);

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            BranchFormViewModel model)
        {
            model.BranchId = 0;

            if (!ModelState.IsValid)
            {
                await LoadLocationsAsync(model);
                return View("Form", model);
            }

            var branch = new Branch
            {
                BranchName = model.BranchName,
                Address = model.Address,
                Phone = model.Phone,
                ImageUrl = model.ImageUrl,
                LocationId = model.LocationId,
                IsAirportBranch = model.IsAirportBranch,
                IsFeatured = model.IsFeatured
            };

            try
            {
                await _branchService.TInsertAsync(branch);

                TempData["SuccessMessage"] =
                    "Şube başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadLocationsAsync(model);

                return View("Form", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _branchService.TGetByIdAsync(id);

            if (branch == null)
                return NotFound();

            var model = new BranchFormViewModel
            {
                BranchId = branch.BranchId,
                BranchName = branch.BranchName,
                Address = branch.Address,
                Phone = branch.Phone,
                ImageUrl = branch.ImageUrl,
                LocationId = branch.LocationId,
                IsAirportBranch = branch.IsAirportBranch,
                IsFeatured = branch.IsFeatured,
                IsActive = branch.IsActive
            };

            await LoadLocationsAsync(model);

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, BranchFormViewModel model)
        {
            if (id <= 0)
                return BadRequest();

            model.BranchId = id;

            if (!ModelState.IsValid)
            {
                await LoadLocationsAsync(model);
                return View("Form", model);
            }

            var branch = new Branch
            {
                BranchId = id,
                BranchName = model.BranchName,
                Address = model.Address,
                Phone = model.Phone,
                ImageUrl = model.ImageUrl,
                LocationId = model.LocationId,
                IsAirportBranch = model.IsAirportBranch,
                IsFeatured = model.IsFeatured,
                IsActive = model.IsActive
            };

            try
            {
                await _branchService.TUpdateAsync(branch);

                TempData["SuccessMessage"] =
                    "Şube başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadLocationsAsync(model);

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
                await _branchService.TDeleteAsync(id);

                TempData["SuccessMessage"] =
                    "Şube pasife alındı.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadLocationsAsync(
            BranchFormViewModel model)
        {
            var locations =
                await _locationService.TGetAllAsync();

            model.Locations = locations
                .Where(x => x.IsActive ||
                    (model.BranchId > 0 &&
                     x.LocationId == model.LocationId))
                .OrderBy(x => x.City)
                .ThenBy(x => x.LocationName)
                .Select(x => new SelectListItem
                {
                    Value = x.LocationId.ToString(),
                    Text = x.City + " - " + x.LocationName
                        + (x.IsActive ? "" : " (Pasif)"),
                    Selected = x.LocationId == model.LocationId
                })
                .ToList();
        }
    }
}
