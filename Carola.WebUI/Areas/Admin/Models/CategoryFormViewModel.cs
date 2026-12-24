
using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class CategoryFormViewModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Kategori adı 2-100 karakter olmalıdır.")]
        [Display(Name = "Kategori adı")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        [RegularExpression(@"^(https?://[^\s]+|/(?!/)[a-zA-Z0-9_./%-]+)$",
    ErrorMessage = "Geçerli bir görsel adresi giriniz.")]
        [Display(Name = "Kategori görseli")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
