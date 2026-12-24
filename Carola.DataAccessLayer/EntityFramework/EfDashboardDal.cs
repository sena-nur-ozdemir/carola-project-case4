using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework;

public sealed class EfDashboardDal : IDashboardDal
{
    private readonly CarolaContext _context;
    public EfDashboardDal(CarolaContext context) => _context = context;

    public async Task<DashboardSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        var ct = cancellationToken;
        var cars = _context.Cars.AsNoTracking();
        var reservations = _context.Reservations.AsNoTracking();
        var today = DateTime.Today;
        var nextWeek = today.AddDays(7);

        var totalCars = await cars.CountAsync(ct);
        var listedCars = await cars.CountAsync(c => c.IsActive && !c.IsUnderMaintenance &&
            c.Brand.IsActive && c.Category.IsActive &&
            c.Branch.IsActive && c.Branch.Location.IsActive, ct);
        var maintenanceCars = await cars.CountAsync(c => c.IsUnderMaintenance, ct);
        var brands = await _context.Brands.CountAsync(b => b.IsActive, ct);
        var branches = await _context.Branches.CountAsync(b => b.IsActive && b.Location.IsActive, ct);
        var customerRecords = await _context.Customers.CountAsync(ct);

        var statusCounts = await reservations.GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);
        int Count(ReservationStatus status) => statusCounts.GetValueOrDefault(status);

        var upcoming = await reservations.CountAsync(r => r.Status == ReservationStatus.Approved &&
            r.PickupDate >= today && r.PickupDate < nextWeek, ct);
        var offers = await reservations.GroupBy(r => r.OfferEmailStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, ct);
        var amount = await reservations
            .Where(r => r.Status == ReservationStatus.Approved || r.Status == ReservationStatus.Completed)
            .SumAsync(r => (decimal?)r.TotalPrice, ct) ?? 0m;
        var recent = await reservations.OrderByDescending(r => r.CreatedDate)
            .ThenByDescending(r => r.ReservationId).Take(6)
            .Select(r => new DashboardReservation(r.ReservationId,
                r.Car.Brand.BrandName + " " + r.Car.Model, r.PickupBranch.BranchName,
                r.PickupDate, r.ReturnDate, r.TotalPrice, r.Status))
            .ToListAsync(ct);

        return new DashboardSnapshot(totalCars, listedCars, maintenanceCars, brands, branches, customerRecords,
            Count(ReservationStatus.Pending), Count(ReservationStatus.Approved),
            Count(ReservationStatus.Completed), Count(ReservationStatus.Cancelled),
            Count(ReservationStatus.Rejected), upcoming,
            offers.GetValueOrDefault(OfferEmailStatus.Sent),
            offers.GetValueOrDefault(OfferEmailStatus.Previewed),
            offers.GetValueOrDefault(OfferEmailStatus.Failed), amount, recent);
    }
}
