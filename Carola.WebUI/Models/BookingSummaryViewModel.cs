using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;
namespace Carola.WebUI.Models;
public sealed record BookingSummaryViewModel(Car Car, ReservationQuote? Quote);
