using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;

namespace Carola.DataAccessLayer.Abstract;

public interface IReservationDal
{
    Task<ReservationQuote> GetQuoteAsync(int carId, DateTime pickup, DateTime dropoff);
    Task<int> CreatePendingAsync(ReservationRequest request);
    Task<ReservationPage> GetPageAsync(ReservationStatus? status, int page);
    Task ReviewAsync(int id, ReservationStatus target, string? note);
    Task<Carola.EntityLayer.Entities.Reservation?> ClaimOfferAsync(int id, bool allowPreviewRetry);
    Task<bool> FinishOfferAsync(int id, int attempt, OfferEmailStatus status, string? error);
}
