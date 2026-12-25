using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete
{
    public class CarManager : ICarService
    {
        private readonly ICarDal _carDal;
        private readonly IBrandDal _brandDal;
        private readonly ICategoryDal _categoryDal;
        private readonly IBranchDal _branchDal;

        public CarManager(
            ICarDal carDal,
            IBrandDal brandDal,
            ICategoryDal categoryDal,
            IBranchDal branchDal)
        {
            _carDal = carDal;
            _brandDal = brandDal;
            _categoryDal = categoryDal;
            _branchDal = branchDal;
        }

        public async Task<List<Car>> TGetAllAsync()
        {
            return await _carDal.GetAllWithDetailsAsync();
        }

        public async Task<Car?> TGetByIdAsync(int id)
        {
            return await _carDal.GetByIdAsync(id);
        }


        public Task<Car?> TGetPublicByIdAsync(int id) => _carDal.GetPublicByIdAsync(id);

        public Task<CarSearchResult> TSearchAsync(CarSearchQuery query)
        {
            if (query.BrandId is <= 0 || query.CategoryId is <= 0 ||
                query.BranchId is <= 0 || query.Seats is <= 0)
                throw new InvalidOperationException("Please select valid filters.");
            if (query.MinPrice is < 0 || query.MaxPrice is < 0 ||
                (query.MinPrice.HasValue && query.MaxPrice.HasValue &&
                 query.MinPrice.Value > query.MaxPrice.Value))
                throw new InvalidOperationException("Please enter a valid price range.");
            if (query.PickupDate.HasValue != query.ReturnDate.HasValue)
                throw new InvalidOperationException("Select both pickup and return dates.");
            if (query.PickupDate is DateTime pickup && query.ReturnDate is DateTime dropoff)
            {
                // The booking flow rents by calendar day, including when a URL contains a time.
                query.PickupDate = pickup.Date;
                query.ReturnDate = dropoff.Date;
                if (pickup.Date < DateTime.Today || dropoff.Date <= pickup.Date)
                    throw new InvalidOperationException("Return must be after pickup, and pickup cannot be in the past.");
            }
            return _carDal.SearchAsync(query);
        }

        public async Task TInsertAsync(Car entity)
        {
            entity.IsActive = true;
            entity.CreatedDate = DateTime.UtcNow;

            await ValidateCarAsync(entity);

            await _carDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Car entity)
        {
            var car = await _carDal.GetByIdAsync(entity.CarId);

            if (car == null)
                throw new InvalidOperationException(
                    "Car not found.");

            await ValidateCarAsync(entity);

            car.BrandId = entity.BrandId;
            car.CategoryId = entity.CategoryId;
            car.BranchId = entity.BranchId;
            car.Model = entity.Model;
            car.ModelYear = entity.ModelYear;
            car.PlateNumber = entity.PlateNumber;
            car.DailyPrice = entity.DailyPrice;
            car.SeatCount = entity.SeatCount;
            car.LuggageCapacity = entity.LuggageCapacity;
            car.Mileage = entity.Mileage;
            car.FuelType = entity.FuelType;
            car.TransmissionType = entity.TransmissionType;
            car.ImageUrl = entity.ImageUrl;
            car.IsActive = entity.IsActive;
            car.IsUnderMaintenance = entity.IsUnderMaintenance;

            await _carDal.UpdateAsync(car);
        }

        public async Task TDeleteAsync(int id)
        {
            var car = await _carDal.GetByIdAsync(id);

            if (car == null)
                throw new InvalidOperationException(
                    "Car not found.");

            car.IsActive = false;

            await _carDal.UpdateAsync(car);
        }

        private async Task ValidateCarAsync(Car entity)
        {
            // Model kontrolü
            if (string.IsNullOrWhiteSpace(entity.Model))
                throw new InvalidOperationException(
                    "Enter the car model.");

            entity.Model = entity.Model.Trim();

            if (entity.Model.Length > 100)
                throw new InvalidOperationException(
                    "The car model cannot exceed 100 characters.");

            // Plaka kontrolü
            if (string.IsNullOrWhiteSpace(entity.PlateNumber))
                throw new InvalidOperationException(
                    "Enter the registration number.");

            entity.PlateNumber = string.Concat(
                entity.PlateNumber.Where(
                    x => !char.IsWhiteSpace(x)))
                .ToUpperInvariant();

            if (entity.PlateNumber.Length > 20)
                throw new InvalidOperationException(
                    "The registration number cannot exceed 20 characters.");

            bool plateExists = await _carDal.ExistsByPlateAsync(
                entity.PlateNumber,
                entity.CarId);

            if (plateExists)
                throw new InvalidOperationException(
                    "A car with this registration number already exists.");

            // Model yılı kontrolü
            if (entity.ModelYear < 1900 ||
                entity.ModelYear > DateTime.Now.Year + 1)
                throw new InvalidOperationException(
                    "Enter a valid model year.");

            // Fiyat kontrolü
            if (entity.DailyPrice < 0.01m ||
                entity.DailyPrice > 9999999999.99m)
                throw new InvalidOperationException(
                    "Enter a valid daily rate.");

            // Kapasite ve kilometre kontrolü
            if (entity.SeatCount <= 0)
                throw new InvalidOperationException(
                    "Enter at least one seat.");

            if (entity.LuggageCapacity < 0)
                throw new InvalidOperationException(
                    "Luggage capacity cannot be negative.");

            if (entity.Mileage < 0)
                throw new InvalidOperationException(
                    "Mileage cannot be negative.");

            if (string.IsNullOrWhiteSpace(entity.FuelType))
                throw new InvalidOperationException(
                    "Select a fuel type.");

            if (string.IsNullOrWhiteSpace(entity.TransmissionType))
                throw new InvalidOperationException(
                    "Select a transmission.");

            // Marka kontrolü
            var brand = await _brandDal.GetByIdAsync(
                entity.BrandId);

            if (brand == null)
                throw new InvalidOperationException(
                    "The selected brand was not found.");

            if (entity.IsActive && !brand.IsActive)
                throw new InvalidOperationException(
                    "An active car requires an active brand.");

            // Kategori kontrolü
            var category = await _categoryDal.GetByIdAsync(
                entity.CategoryId);

            if (category == null)
                throw new InvalidOperationException(
                    "The selected category was not found.");

            if (entity.IsActive && !category.IsActive)
                throw new InvalidOperationException(
                    "An active car requires an active category.");

            // Şube kontrolü
            var branch = await _branchDal.GetByIdAsync(
                entity.BranchId);

            if (branch == null)
                throw new InvalidOperationException(
                    "The selected branch was not found.");

            if (entity.IsActive && !branch.IsActive)
                throw new InvalidOperationException(
                    "An active car requires an active branch.");
        }
    }
}
