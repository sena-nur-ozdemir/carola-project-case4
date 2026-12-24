using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class CarFormViewModel
    {
        public int CarId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Marka seçiniz.")]
        [Display(Name = "Marka")]
        public int BrandId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Şube seçiniz.")]
        [Display(Name = "Şube")]
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Model zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Model")]
        public string Model { get; set; } = string.Empty;

        [Range(1900, 2100, ErrorMessage = "Geçerli bir model yılı giriniz.")]
        [Display(Name = "Model yılı")]
        public int ModelYear { get; set; } = DateTime.Now.Year;

        [Required(ErrorMessage = "Plaka zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Plaka")]
        public string PlateNumber { get; set; } = string.Empty;

        [Range(0.01, 9999999999.99, ErrorMessage = "Geçerli bir fiyat giriniz.")]
        [Display(Name = "Günlük kiralama fiyatı (₺)")]
        public decimal DailyPrice { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Koltuk sayısı pozitif olmalıdır.")]
        [Display(Name = "Koltuk sayısı")]
        public int SeatCount { get; set; } = 5;

        [Range(0, int.MaxValue)]
        [Display(Name = "Bagaj kapasitesi (litre)")]
        public int LuggageCapacity { get; set; }

        [Range(0, int.MaxValue)]
        [Display(Name = "Kilometre")]
        public int Mileage { get; set; }

        [Required(ErrorMessage = "Yakıt türü seçiniz.")]
        [RegularExpression("^(Benzin|Dizel|Elektrik|Hibrit|LPG)$")]
        [Display(Name = "Yakıt türü")]
        public string FuelType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vites türü seçiniz.")]
        [RegularExpression("^(Otomatik|Manuel|Yarı Otomatik)$")]
        [Display(Name = "Vites türü")]
        public string TransmissionType { get; set; } = string.Empty;

        [StringLength(500)]
        [RegularExpression(
            @"^(https?://[^\s]+|/(?!/)[a-zA-Z0-9_./%-]+)$",
            ErrorMessage = "Geçerli bir görsel adresi giriniz.")]
        [Display(Name = "Araç görseli")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Araç aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Araç bakımda")]
        public bool IsUnderMaintenance { get; set; }

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> Brands { get; set; } = new();

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> Categories { get; set; } = new();

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> Branches { get; set; } = new();
    }
}