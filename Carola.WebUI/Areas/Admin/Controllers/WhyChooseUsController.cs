using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class WhyChooseUsController : Controller
    {
        private readonly IWhyChooseUsService _whyChooseUsService;

        public WhyChooseUsController(
            IWhyChooseUsService whyChooseUsService)
        {
            _whyChooseUsService = whyChooseUsService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await _whyChooseUsService.TGetAllAsync();

            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new WhyChooseUsFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            WhyChooseUsFormViewModel form)
        {
            form.WhyChooseUsId = 0;

            if (!ModelState.IsValid)
                return View("Form", form);

            try
            {
                await _whyChooseUsService.TInsertAsync(ToEntity(form));

                TempData["SuccessMessage"] = "Kayıt başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View("Form", form);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _whyChooseUsService.TGetByIdAsync(id);

            if (item == null)
                return NotFound();

            return View("Form", new WhyChooseUsFormViewModel
            {
                WhyChooseUsId = item.WhyChooseUsId,
                Title = item.Title,
                Description = item.Description,
                IconClass = item.IconClass,
                ImageUrl = item.ImageUrl,
                DisplayOrder = item.DisplayOrder,
                IsActive = item.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id, WhyChooseUsFormViewModel form)
        {
            if (id <= 0)
                return BadRequest();

            form.WhyChooseUsId = id;

            if (!ModelState.IsValid)
                return View("Form", form);

            try
            {
                await _whyChooseUsService.TUpdateAsync(ToEntity(form));

                TempData["SuccessMessage"] = "Kayıt başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View("Form", form);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest();

            try
            {
                await _whyChooseUsService.TDeleteAsync(id);

                TempData["SuccessMessage"] = "Kayıt pasife alındı.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private static WhyChooseUs ToEntity(
            WhyChooseUsFormViewModel form)
        {
            return new WhyChooseUs
            {
                WhyChooseUsId = form.WhyChooseUsId,
                Title = form.Title,
                Description = form.Description,
                IconClass = form.IconClass,
                ImageUrl = form.ImageUrl,
                DisplayOrder = form.DisplayOrder,
                IsActive = form.IsActive
            };
        }
    }
}