using System.ComponentModel.DataAnnotations;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Http;

namespace Carola.WebUI.Models;

public sealed class BookingViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a car.")] public int CarId { get; set; }
    [Required(ErrorMessage = "Select a pickup date."), DataType(DataType.Date)] public DateTime? PickupDate { get; set; }
    [Required(ErrorMessage = "Select a return date."), DataType(DataType.Date)] public DateTime? ReturnDate { get; set; }
    [Required(ErrorMessage = "Enter your email address."), EmailAddress(ErrorMessage = "Enter a valid email address."), StringLength(254)] public string Email { get; set; } = "";
    [StringLength(40), Phone(ErrorMessage = "Enter a valid phone number.")] public string? Phone { get; set; }
    [StringLength(50, ErrorMessage = "Coupon codes can contain up to 50 characters.")]
    public string? CouponCode { get; set; }
    public IFormFile? LicenseImage { get; set; }
    public IFormFile? SupportingLicenseImage { get; set; }
    public bool Consent { get; set; }
    [BindNever, ValidateNever] public Car Car { get; set; } = null!;
    [BindNever, ValidateNever] public ReservationQuote? Quote { get; set; }
    [BindNever, ValidateNever] public string? QuoteError { get; set; }
}
