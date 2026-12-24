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
            if (query.PickupDate.HasValue &&
                (query.PickupDate.Value.Date < DateTime.Today ||
                 query.ReturnDate!.Value <= query.PickupDate.Value))
                throw new InvalidOperationException("Return must be after pickup, and pickup cannot be in the past.");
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
                    "Araç bulunamadı.");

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
                    "Araç bulunamadı.");

            car.IsActive = false;

            await _carDal.UpdateAsync(car);
        }

        private async Task ValidateCarAsync(Car entity)
        {
            // Model kontrolü
            if (string.IsNullOrWhiteSpace(entity.Model))
                throw new InvalidOperationException(
                    "Araç modeli boş olamaz.");

            entity.Model = entity.Model.Trim();

            if (entity.Model.Length > 100)
                throw new InvalidOperationException(
                    "Araç modeli en fazla 100 karakter olabilir.");

            // Plaka kontrolü
            if (string.IsNullOrWhiteSpace(entity.PlateNumber))
                throw new InvalidOperationException(
                    "Plaka boş olamaz.");

            entity.PlateNumber = string.Concat(
                entity.PlateNumber.Where(
                    x => !char.IsWhiteSpace(x)))
                .ToUpperInvariant();

            if (entity.PlateNumber.Length > 20)
                throw new InvalidOperationException(
                    "Plaka en fazla 20 karakter olabilir.");

            bool plateExists = await _carDal.ExistsByPlateAsync(
                entity.PlateNumber,
                entity.CarId);

            if (plateExists)
                throw new InvalidOperationException(
                    "Bu plakaya sahip bir araç zaten mevcut.");

            // Model yılı kontrolü
            if (entity.ModelYear < 1900 ||
                entity.ModelYear > DateTime.Now.Year + 1)
                throw new InvalidOperationException(
                    "Geçerli bir model yılı giriniz.");

            // Fiyat kontrolü
            if (entity.DailyPrice < 0.01m ||
                entity.DailyPrice > 9999999999.99m)
                throw new InvalidOperationException(
                    "Geçerli bir günlük kiralama ücreti giriniz.");

            // Kapasite ve kilometre kontrolü
            if (entity.SeatCount <= 0)
                throw new InvalidOperationException(
                    "Koltuk sayısı sıfırdan büyük olmalıdır.");

            if (entity.LuggageCapacity < 0)
                throw new InvalidOperationException(
                    "Bagaj kapasitesi negatif olamaz.");

            if (entity.Mileage < 0)
                throw new InvalidOperationException(
                    "Kilometre negatif olamaz.");

            if (string.IsNullOrWhiteSpace(entity.FuelType))
                throw new InvalidOperationException(
                    "Yakıt türü seçilmelidir.");

            if (string.IsNullOrWhiteSpace(entity.TransmissionType))
                throw new InvalidOperationException(
                    "Vites türü seçilmelidir.");

            // Marka kontrolü
            var brand = await _brandDal.GetByIdAsync(
                entity.BrandId);

            if (brand == null)
                throw new InvalidOperationException(
                    "Seçilen marka bulunamadı.");

            if (entity.IsActive && !brand.IsActive)
                throw new InvalidOperationException(
                    "Pasif markaya aktif araç eklenemez.");

            // Kategori kontrolü
            var category = await _categoryDal.GetByIdAsync(
                entity.CategoryId);

            if (category == null)
                throw new InvalidOperationException(
                    "Seçilen kategori bulunamadı.");

            if (entity.IsActive && !category.IsActive)
                throw new InvalidOperationException(
                    "Pasif kategoriye aktif araç eklenemez.");

            // Şube kontrolü
            var branch = await _branchDal.GetByIdAsync(
                entity.BranchId);

            if (branch == null)
                throw new InvalidOperationException(
                    "Seçilen şube bulunamadı.");

            if (entity.IsActive && !branch.IsActive)
                throw new InvalidOperationException(
                    "Pasif şubeye aktif araç eklenemez.");
        }
    }
}
