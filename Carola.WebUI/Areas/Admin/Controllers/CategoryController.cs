
using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.TGetAllAsync();

            return View(categories
                .OrderBy(x => x.CategoryName)
                .ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new CategoryFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CategoryFormViewModel model)
        {
            model.CategoryId = 0;

            if (!ModelState.IsValid)
                return View("Form", model);

            var category = new Category
            {
                CategoryName = model.CategoryName,
                ImageUrl = model.ImageUrl
            };

            try
            {
                await _categoryService.TInsertAsync(category);

                TempData["SuccessMessage"] =
                    "Kategori başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    nameof(model.CategoryName), ex.Message);

                return View("Form", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category =
                await _categoryService.TGetByIdAsync(id);

            if (category == null)
                return NotFound();

            var model = new CategoryFormViewModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                ImageUrl = category.ImageUrl,
                IsActive = category.IsActive
            };

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, CategoryFormViewModel model)
        {
            if (id <= 0)
                return BadRequest();

            model.CategoryId = id;

            if (!ModelState.IsValid)
                return View("Form", model);

            var category = new Category
            {
                CategoryId = id,
                CategoryName = model.CategoryName,
                ImageUrl = model.ImageUrl,
                IsActive = model.IsActive
            };

            try
            {
                await _categoryService.TUpdateAsync(category);

                TempData["SuccessMessage"] =
                    "Kategori güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    nameof(model.CategoryName), ex.Message);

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
                await _categoryService.TDeleteAsync(id);

                TempData["SuccessMessage"] =
                    "Kategori pasife alındı.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
