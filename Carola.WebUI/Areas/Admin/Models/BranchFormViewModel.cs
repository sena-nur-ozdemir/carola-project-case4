using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class BranchFormViewModel
    {
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Şube adı zorunludur.")]
        [StringLength(150, MinimumLength = 2,
            ErrorMessage = "Şube adı 2-150 karakter arasında olmalıdır.")]
        [Display(Name = "Şube adı")]
        public string BranchName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(500)]
        [Display(Name = "Adres")]
        public string Address { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        [StringLength(500)]
        [RegularExpression(@"^(https?://[^\s]+|/(?!/)[a-zA-Z0-9_./%-]+)$",
            ErrorMessage = "Geçerli bir görsel adresi giriniz.")]
        [Display(Name = "Şube görseli")]
        public string? ImageUrl { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Lokasyon seçilmelidir.")]
        [Display(Name = "Lokasyon")]
        public int LocationId { get; set; }

        [Display(Name = "Havalimanı şubesi")]
        public bool IsAirportBranch { get; set; }

        [Display(Name = "Ana sayfada öne çıkar")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> Locations { get; set; }
            = new List<SelectListItem>();
    }
}
