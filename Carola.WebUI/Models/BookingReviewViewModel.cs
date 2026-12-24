using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;

namespace Carola.WebUI.Models;

public sealed record BookingReviewViewModel(string Ticket, Car Car, ReservationQuote Quote,
    DriverLicenseReadResult Identity, string Email, string? Phone);
