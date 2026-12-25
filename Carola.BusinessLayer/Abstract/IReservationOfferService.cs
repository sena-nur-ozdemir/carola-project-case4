using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract;

public interface IReservationOfferService
{
    bool IsLiveDelivery { get; }
    Task<OfferDeliveryResult> TDispatchAsync(int reservationId, int expectedAttempts);
}
