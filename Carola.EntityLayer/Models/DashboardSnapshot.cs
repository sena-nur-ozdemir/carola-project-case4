using Carola.EntityLayer.Enums;

namespace Carola.EntityLayer.Models;

public sealed record DashboardReservation(
    int Id, string Vehicle, string Branch, DateTime PickupDate,
    DateTime ReturnDate, decimal TotalPrice, ReservationStatus Status);

public sealed record DashboardSnapshot(
    int TotalCars, int ListedCars, int MaintenanceCars,
    int ActiveBrands, int ActiveBranches, int CustomerRecords,
    int Pending, int Approved, int Completed, int Cancelled, int Rejected,
    int UpcomingPickups, int OffersSent, int OffersPreviewed, int OffersFailed,
    decimal ConfirmedBookingValue, IReadOnlyList<DashboardReservation> Recent)
{
    public int TotalReservations => Pending + Approved + Completed + Cancelled + Rejected;
}
