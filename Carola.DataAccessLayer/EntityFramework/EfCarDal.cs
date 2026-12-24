using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Concrete;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;
using Carola.EntityLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework
{
    public class EfCarDal : GenericRepository<Car>, ICarDal
    {
        public EfCarDal(CarolaContext context)
            : base(context)
        {
        }

        public async Task<List<Car>> GetAllWithDetailsAsync()
        {
            return await _context.Cars
                .Include(x => x.Brand)
                .Include(x => x.Category)
                .Include(x => x.Branch)
                    .ThenInclude(x => x.Location)
                .AsNoTracking()
                .ToListAsync();
        }


        // Public catalog must not show inactive or maintenance vehicles,
        // nor cars whose related brand/category/branch/location is inactive.
        private IQueryable<Car> PublicCars() => _context.Cars.AsNoTracking()
            .Where(x => x.IsActive && !x.IsUnderMaintenance &&
                x.Brand.IsActive && x.Category.IsActive &&
                x.Branch.IsActive && x.Branch.Location.IsActive);

        private static IQueryable<Car> WithDetails(IQueryable<Car> query) =>
            query.Include(x => x.Brand).Include(x => x.Category)
                .Include(x => x.Branch).ThenInclude(x => x.Location);

        public Task<Car?> GetPublicByIdAsync(int id) =>
            WithDetails(PublicCars()).FirstOrDefaultAsync(x => x.CarId == id);

        public async Task<CarSearchResult> SearchAsync(CarSearchQuery filter)
        {
            const int pageSize = 6;
            var query = PublicCars();
            if (filter.BrandId.HasValue) query = query.Where(x => x.BrandId == filter.BrandId.Value);
            if (filter.CategoryId.HasValue) query = query.Where(x => x.CategoryId == filter.CategoryId.Value);
            if (filter.BranchId.HasValue) query = query.Where(x => x.BranchId == filter.BranchId.Value);
            if (filter.Seats.HasValue) query = query.Where(x => x.SeatCount >= filter.Seats.Value);
            if (filter.MinPrice.HasValue) query = query.Where(x => x.DailyPrice >= filter.MinPrice.Value);
            if (filter.MaxPrice.HasValue) query = query.Where(x => x.DailyPrice <= filter.MaxPrice.Value);

            if (filter.PickupDate is DateTime pickup && filter.ReturnDate is DateTime dropoff)
            {
                // Half-open intervals [pickup, return): adjacent rentals don't overlap.
                query = query.Where(c => !_context.Reservations.Any(r =>
                    r.CarId == c.CarId &&
                    (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved) &&
                    r.PickupDate < dropoff && pickup < r.ReturnDate));
            }

            int count = await query.CountAsync();
            int lastPage = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
            int page = Math.Clamp(filter.Page, 1, lastPage);
            var cars = await WithDetails(query)
                .OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.CarId)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return new CarSearchResult(cars, count, page, pageSize);
        }

        public async Task<bool> ExistsByPlateAsync(
            string plateNumber,
            int excludedId = 0)
        {
            return await _context.Cars.AnyAsync(x =>
                x.PlateNumber == plateNumber &&
                x.CarId != excludedId);
        }
    }
}
