using System.ComponentModel.DataAnnotations;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Http;

namespace Carola.WebUI.Models;

public sealed class BookingViewModel
{
    [Range(1, int.MaxValue)] public int CarId { get; set; }
    [Required, DataType(DataType.Date)] public DateTime? PickupDate { get; set; }
    [Required, DataType(DataType.Date)] public DateTime? ReturnDate { get; set; }
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
    [StringLength(40), Phone] public string? Phone { get; set; }
    public IFormFile? LicenseImage { get; set; }
    public bool Consent { get; set; }
    [BindNever, ValidateNever] public Car Car { get; set; } = null!;
    [BindNever, ValidateNever] public ReservationQuote? Quote { get; set; }
    [BindNever, ValidateNever] public string? QuoteError { get; set; }
}
