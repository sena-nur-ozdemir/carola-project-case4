using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract;

public interface IReservationService
{
    Task<ReservationQuote> TGetQuoteAsync(int carId, DateTime pickup, DateTime dropoff);
    Task<int> TCreatePendingAsync(ReservationRequest request);
    Task<ReservationPage> TGetPageAsync(ReservationStatus? status, int page);
    Task TReviewAsync(int id, ReservationStatus target, string? note);
}
