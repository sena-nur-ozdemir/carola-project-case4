using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete
{
    public class BranchManager : IBranchService
    {
        private readonly IBranchDal _branchDal;
        private readonly ILocationDal _locationDal;

        public BranchManager(
            IBranchDal branchDal,
            ILocationDal locationDal)
        {
            _branchDal = branchDal;
            _locationDal = locationDal;
        }

        public async Task<List<Branch>> TGetAllAsync()
        {
            return await _branchDal.GetAllWithLocationAsync();
        }

        public async Task<Branch?> TGetByIdAsync(int id)
        {
            return await _branchDal.GetByIdAsync(id);
        }

        public async Task TInsertAsync(Branch entity)
        {
            entity.IsActive = true;

            await ValidateBranchAsync(entity);

            await _branchDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Branch entity)
        {
            var branch = await _branchDal
                .GetByIdAsync(entity.BranchId);

            if (branch == null)
                throw new InvalidOperationException(
                    "Şube bulunamadı.");

            await ValidateBranchAsync(entity);

            if (!entity.IsActive)
            {
                await CheckActiveCarsAsync(entity.BranchId);
            }

            branch.BranchName = entity.BranchName;
            branch.Address = entity.Address;
            branch.Phone = entity.Phone;
            branch.ImageUrl = entity.ImageUrl;
            branch.LocationId = entity.LocationId;
            branch.IsAirportBranch = entity.IsAirportBranch;
            branch.IsFeatured = entity.IsFeatured;
            branch.IsActive = entity.IsActive;

            await _branchDal.UpdateAsync(branch);
        }

        public async Task TDeleteAsync(int id)
        {
            var branch = await _branchDal.GetByIdAsync(id);

            if (branch == null)
                throw new InvalidOperationException(
                    "Şube bulunamadı.");

            await CheckActiveCarsAsync(id);

            branch.IsActive = false;

            await _branchDal.UpdateAsync(branch);
        }

        private async Task ValidateBranchAsync(Branch entity)
        {
            if (string.IsNullOrWhiteSpace(entity.BranchName))
                throw new InvalidOperationException(
                    "Şube adı boş olamaz.");

            entity.BranchName = entity.BranchName.Trim();

            if (entity.BranchName.Length < 2 ||
                entity.BranchName.Length > 150)
                throw new InvalidOperationException(
                    "Şube adı 2-150 karakter arasında olmalıdır.");

            if (string.IsNullOrWhiteSpace(entity.Address))
                throw new InvalidOperationException(
                    "Şube adresi boş olamaz.");

            entity.Address = entity.Address.Trim();

            if (entity.Address.Length > 500)
                throw new InvalidOperationException(
                    "Adres en fazla 500 karakter olabilir.");

            if (entity.LocationId <= 0)
                throw new InvalidOperationException(
                    "Lokasyon seçilmelidir.");

            var location = await _locationDal
                .GetByIdAsync(entity.LocationId);

            if (location == null)
                throw new InvalidOperationException(
                    "Seçilen lokasyon bulunamadı.");

            if (entity.IsActive && !location.IsActive)
                throw new InvalidOperationException(
                    "Pasif lokasyona aktif şube bağlanamaz.");

            bool exists = await _branchDal.ExistsAsync(
                entity.BranchName,
                entity.LocationId,
                entity.BranchId);

            if (exists)
                throw new InvalidOperationException(
                    "Bu lokasyonda aynı isimde şube zaten mevcut.");
        }

        private async Task CheckActiveCarsAsync(int branchId)
        {
            bool hasActiveCars = await _branchDal
                .HasActiveCarsAsync(branchId);

            if (hasActiveCars)
                throw new InvalidOperationException(
                    "Aktif araçları bulunan şube pasife alınamaz.");
        }
    }
}
