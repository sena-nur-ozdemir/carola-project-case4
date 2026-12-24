
using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete
{
    public class LocationManager : ILocationService
    {
        private readonly ILocationDal _locationDal;

        public LocationManager(ILocationDal locationDal)
        {
            _locationDal = locationDal;
        }

        public async Task<List<Location>> TGetAllAsync()
        {
            return await _locationDal.GetAllAsync();
        }

        public async Task<Location?> TGetByIdAsync(int id)
        {
            return await _locationDal.GetByIdAsync(id);
        }

        public async Task TInsertAsync(Location entity)
        {
            await ValidateLocationAsync(entity);

            entity.IsActive = true;

            await _locationDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Location entity)
        {
            var location = await _locationDal
                .GetByIdAsync(entity.LocationId);

            if (location == null)
                throw new InvalidOperationException(
                    "Lokasyon bulunamadı.");

            await ValidateLocationAsync(entity);

            if (!entity.IsActive)
            {
                await CheckActiveBranchesAsync(
                    entity.LocationId);
            }

            location.LocationName = entity.LocationName;
            location.City = entity.City;
            location.IsActive = entity.IsActive;

            await _locationDal.UpdateAsync(location);
        }

        public async Task TDeleteAsync(int id)
        {
            var location = await _locationDal
                .GetByIdAsync(id);

            if (location == null)
                throw new InvalidOperationException(
                    "Lokasyon bulunamadı.");

            await CheckActiveBranchesAsync(id);

            location.IsActive = false;

            await _locationDal.UpdateAsync(location);
        }

        private async Task ValidateLocationAsync(
            Location entity)
        {
            if (string.IsNullOrWhiteSpace(entity.LocationName))
                throw new InvalidOperationException(
                    "Lokasyon adı boş olamaz.");

            if (string.IsNullOrWhiteSpace(entity.City))
                throw new InvalidOperationException(
                    "Şehir adı boş olamaz.");

            entity.LocationName = entity.LocationName.Trim();
            entity.City = entity.City.Trim();

            if (entity.LocationName.Length < 2 ||
                entity.LocationName.Length > 100)
                throw new InvalidOperationException(
                    "Lokasyon adı 2-100 karakter arasında olmalıdır.");

            if (entity.City.Length < 2 ||
                entity.City.Length > 100)
                throw new InvalidOperationException(
                    "Şehir adı 2-100 karakter arasında olmalıdır.");

            bool exists = await _locationDal.ExistsAsync(
                entity.LocationName,
                entity.City,
                entity.LocationId);

            if (exists)
                throw new InvalidOperationException(
                    "Bu şehirde aynı lokasyon zaten mevcut.");
        }

        private async Task CheckActiveBranchesAsync(
            int locationId)
        {
            bool hasActiveBranches = await _locationDal
                .HasActiveBranchesAsync(locationId);

            if (hasActiveBranches)
                throw new InvalidOperationException(
                    "Aktif şubesi bulunan lokasyon pasife alınamaz.");
        }
    }
}
