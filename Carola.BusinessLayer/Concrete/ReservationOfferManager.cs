using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete;

public sealed class ReservationOfferManager : IReservationOfferService
{
    private readonly IReservationDal _dal;
    private readonly IReservationOfferSender _sender;

    public ReservationOfferManager(IReservationDal dal, IReservationOfferSender sender)
    {
        _dal = dal;
        _sender = sender;
    }

    public bool IsLiveDelivery => _sender.IsLiveDelivery;

    public async Task<OfferDeliveryResult> TDispatchAsync(int reservationId, int expectedAttempts)
    {
        if (reservationId <= 0 || expectedAttempts < 0) throw new InvalidOperationException("Invalid booking or delivery attempt.");
        var reservation = await _dal.ClaimOfferAsync(reservationId, expectedAttempts, _sender.IsLiveDelivery);
        if (reservation == null)
            return new(OfferEmailStatus.None, "This offer is ineligible, has expired or has already been processed.");

        OfferDeliveryResult result;
        try
        {
            result = await _sender.SendAsync(reservation);
        }
        catch (Exception)
        {
            result = new(OfferEmailStatus.Failed, "Unable to prepare or send the offer. Check the email settings.");
        }

        if (!await _dal.FinishOfferAsync(reservationId, reservation.OfferEmailAttempts, result.Status, result.Error))
            throw new InvalidOperationException("Unable to save the delivery result. Check the email status.");

        return result;
    }
}
