using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Carola.WebUI.Areas.Admin.Models
{
    public class CarFormViewModel
    {
        public int CarId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a brand.")]
        [Display(Name = "Brand")]
        public int BrandId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a branch.")]
        [Display(Name = "Branch")]
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Enter the car model.")]
        [StringLength(100)]
        [Display(Name = "Model")]
        public string Model { get; set; } = string.Empty;

        [Range(1900, 2100, ErrorMessage = "Enter a valid model year.")]
        [Display(Name = "Model year")]
        public int ModelYear { get; set; } = DateTime.Now.Year;

        [Required(ErrorMessage = "Enter the registration number.")]
        [StringLength(30)]
        [Display(Name = "Registration number")]
        public string PlateNumber { get; set; } = string.Empty;

        [Range(0.01, 9999999999.99, ErrorMessage = "Enter a valid daily rate.")]
        [Display(Name = "Daily rate (₺)")]
        public decimal DailyPrice { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Enter at least one seat.")]
        [Display(Name = "Number of seats")]
        public int SeatCount { get; set; } = 5;

        [Range(0, int.MaxValue, ErrorMessage = "Luggage capacity cannot be negative.")]
        [Display(Name = "Luggage capacity (litres)")]
        public int LuggageCapacity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Mileage cannot be negative.")]
        [Display(Name = "Mileage (km)")]
        public int Mileage { get; set; }

        [Required(ErrorMessage = "Select a fuel type.")]
        [RegularExpression("^(Benzin|Dizel|Elektrik|Hibrit|LPG)$", ErrorMessage = "Select a valid fuel type.")]
        [Display(Name = "Fuel type")]
        public string FuelType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select a transmission.")]
        [RegularExpression("^(Otomatik|Manuel|Yarı Otomatik)$", ErrorMessage = "Select a valid transmission.")]
        [Display(Name = "Transmission")]
        public string TransmissionType { get; set; } = string.Empty;

        [StringLength(500)]
        [RegularExpression(
            @"^(https?://[^\s]+|/(?!/)[a-zA-Z0-9_./%-]+)$",
            ErrorMessage = "Enter a valid image URL.")]
        [Display(Name = "Vehicle image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Under maintenance")]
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