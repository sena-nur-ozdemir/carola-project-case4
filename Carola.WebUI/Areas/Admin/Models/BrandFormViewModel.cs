using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class BrandFormViewModel
    {
        public int BrandId { get; set; }

        [Required(ErrorMessage = "Marka adı zorunludur.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Marka adı 2-100 karakter olmalıdır.")]
        [Display(Name = "Marka adı")]
        public string BrandName { get; set; } = string.Empty;

        [Display(Name = "Ülke")]
        public string? Country { get; set; }

        [Url(ErrorMessage = "Geçerli bir URL giriniz.")]
        [Display(Name = "Logo URL")]
        public string? LogoUrl { get; set; }

        [Display(Name = "Öne çıkan marka")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
