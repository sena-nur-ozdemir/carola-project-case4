using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract;

public interface IReservationOfferSender
{
    bool IsLiveDelivery { get; }
    Task<OfferDeliveryResult> SendAsync(Reservation reservation);
}
