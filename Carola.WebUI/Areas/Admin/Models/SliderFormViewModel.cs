using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class SliderFormViewModel
    {
        public int SliderId { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Görsel adresi zorunludur.")]
        [StringLength(500, ErrorMessage = "Görsel adresi en fazla 500 karakter olabilir.")]
        [Display(Name = "Görsel adresi")]
        public string ImageUrl { get; set; } = string.Empty;

        [Display(Name = "Buton metni")]
        public string? ButtonText { get; set; }

        [Display(Name = "Buton bağlantısı")]
        public string? ButtonUrl { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Gösterim sırası negatif olamaz.")]
        [Display(Name = "Gösterim sırası")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}