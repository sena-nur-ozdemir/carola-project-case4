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

    public async Task<OfferDeliveryResult> TDispatchAsync(int reservationId)
    {
        if (reservationId <= 0) throw new InvalidOperationException("Geçersiz rezervasyon.");
        var reservation = await _dal.ClaimOfferAsync(reservationId, _sender.IsLiveDelivery);
        if (reservation == null)
            return new(OfferEmailStatus.None, "Teklif gönderime uygun değil, süresi dolmuş veya daha önce işlenmiş.");

        OfferDeliveryResult result;
        try
        {
            result = await _sender.SendAsync(reservation);
        }
        catch (Exception)
        {
            result = new(OfferEmailStatus.Failed, "Teklif hazırlanamadı veya gönderilemedi. Ayarları kontrol edin.");
        }

        if (!await _dal.FinishOfferAsync(reservationId, reservation.OfferEmailAttempts, result.Status, result.Error))
            throw new InvalidOperationException("Gönderim sonucu kaydedilemedi. Durumu kontrol edin.");

        return result;
    }
}
