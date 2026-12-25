using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract;

public interface IReservationService
{
    Task<ReservationQuote> TGetQuoteAsync(int carId, DateTime pickup, DateTime dropoff, CouponClaim? coupon = null);
    Task<int> TCreatePendingAsync(ReservationRequest request);
    Task<ReservationPage> TGetPageAsync(ReservationStatus? status, int page);
    Task TReviewAsync(int id, ReservationStatus expectedStatus, ReservationStatus target, string? note);
}
