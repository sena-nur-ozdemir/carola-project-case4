using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var brands = await _brandService.TGetAllAsync();
            return View(brands.OrderBy(x => x.BrandName).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new BrandFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BrandFormViewModel model)
        {
            model.BrandId = 0;
            if (!ModelState.IsValid)
                return View("Form", model);

            var brand = new Brand
            {
                BrandName = model.BrandName,
                Country = model.Country,
                LogoUrl = model.LogoUrl,
                IsFeatured = model.IsFeatured
            };

            try
            {
                await _brandService.TInsertAsync(brand);
                TempData["SuccessMessage"] = "Marka başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.BrandName), ex.Message);
                return View("Form", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var brand = await _brandService.TGetByIdAsync(id);
            if (brand == null) return NotFound();

            var model = new BrandFormViewModel
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
                Country = brand.Country,
                LogoUrl = brand.LogoUrl,
                IsFeatured = brand.IsFeatured,
                IsActive = brand.IsActive
            };
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BrandFormViewModel model)
        {
            if (id <= 0) return BadRequest();
            model.BrandId = id;
            if (!ModelState.IsValid) return View("Form", model);

            var brand = new Brand
            {
                BrandId = id,
                BrandName = model.BrandName,
                Country = model.Country,
                LogoUrl = model.LogoUrl,
                IsFeatured = model.IsFeatured,
                IsActive = model.IsActive
            };

            try
            {
                await _brandService.TUpdateAsync(brand);
                TempData["SuccessMessage"] = "Marka güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.BrandName), ex.Message);
                return View("Form", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            if (id <= 0) return BadRequest();
            try
            {
                await _brandService.TDeleteAsync(id);
                TempData["SuccessMessage"] = "Marka pasife alındı.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
