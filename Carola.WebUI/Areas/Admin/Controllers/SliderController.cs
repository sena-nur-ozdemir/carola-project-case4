using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Carola.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminOnly")]
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;

        private readonly IDemoContentService _demoContent;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<SliderController> _logger;

        public SliderController(ISliderService sliderService, IDemoContentService demoContent,
            IWebHostEnvironment environment, ILogger<SliderController> logger)
        {
            _sliderService = sliderService;
            _demoContent = demoContent;
            _environment = environment;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["DemoEnabled"] = _environment.IsDevelopment();
            var sliders = await _sliderService.TGetAllAsync();
            return View(sliders);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyPortfolioImages(CancellationToken cancellationToken)
        {
            if (!_environment.IsDevelopment()) return NotFound();
            try
            {
                var result = await _demoContent.TApplyPortfolioImagesAsync(cancellationToken);
                TempData["SuccessMessage"] = $"Portföy görselleri: {result.SlidersUpdated} slider ve {result.CategoriesUpdated} kategori güncellendi. Diğer kayıtlar değişmedi.";
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning("Portfolio image update failed: {Type}", ex.GetType().Name);
                TempData["ErrorMessage"] = "Görseller güncellenemedi. Veritabanı bağlantısını kontrol edin.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("Form", new SliderFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SliderFormViewModel form)
        {
            form.SliderId = 0;

            if (!ModelState.IsValid)
                return View("Form", form);

            try
            {
                await _sliderService.TInsertAsync(ToEntity(form));

                TempData["SuccessMessage"] = "Slider başarıyla eklendi.";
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
            var slider = await _sliderService.TGetByIdAsync(id);

            if (slider == null)
                return NotFound();

            return View("Form", new SliderFormViewModel
            {
                SliderId = slider.SliderId,
                Title = slider.Title,
                Description = slider.Description,
                ImageUrl = slider.ImageUrl,
                ButtonText = slider.ButtonText,
                ButtonUrl = slider.ButtonUrl,
                DisplayOrder = slider.DisplayOrder,
                IsActive = slider.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id, SliderFormViewModel form)
        {
            if (id <= 0)
                return BadRequest();

            form.SliderId = id;

            if (!ModelState.IsValid)
                return View("Form", form);

            try
            {
                await _sliderService.TUpdateAsync(ToEntity(form));

                TempData["SuccessMessage"] = "Slider güncellendi.";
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
                await _sliderService.TDeleteAsync(id);
                TempData["SuccessMessage"] = "Slider pasife alındı.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private static Slider ToEntity(SliderFormViewModel form)
        {
            return new Slider
            {
                SliderId = form.SliderId,
                Title = form.Title,
                Description = form.Description,
                ImageUrl = form.ImageUrl,
                ButtonText = form.ButtonText,
                ButtonUrl = form.ButtonUrl,
                DisplayOrder = form.DisplayOrder,
                IsActive = form.IsActive
            };
        }
    }
}