using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class LocationFormViewModel
    {
        public int LocationId { get; set; }

        [Required(ErrorMessage = "Lokasyon adı zorunludur.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Lokasyon adı 2-100 karakter olmalıdır.")]
        [Display(Name = "Lokasyon adı")]
        public string LocationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir adı zorunludur.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Şehir adı 2-100 karakter olmalıdır.")]
        [Display(Name = "Şehir")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
