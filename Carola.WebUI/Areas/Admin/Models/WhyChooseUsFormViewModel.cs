using System.ComponentModel.DataAnnotations;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class WhyChooseUsFormViewModel
    {
        public int WhyChooseUsId { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "İkon sınıfı")]
        public string? IconClass { get; set; }

        [Display(Name = "Görsel adresi")]
        public string? ImageUrl { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Gösterim sırası negatif olamaz.")]
        [Display(Name = "Gösterim sırası")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}