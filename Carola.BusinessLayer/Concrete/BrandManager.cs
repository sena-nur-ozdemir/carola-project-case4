using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete
{
    public class BrandManager : IBrandService
    {
        private readonly IBrandDal _brandDal;

        public BrandManager(IBrandDal brandDal)
        {
            _brandDal = brandDal;
        }

        public async Task<List<Brand>> TGetAllAsync()
        {
            return await _brandDal.GetAllAsync();
        }

        public async Task<Brand?> TGetByIdAsync(int id)
        {
            return await _brandDal.GetByIdAsync(id);
        }

        public async Task TInsertAsync(Brand entity)
        {
            await ValidateBrandAsync(entity);

            entity.CreatedDate = DateTime.UtcNow;
            entity.IsActive = true;

            await _brandDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Brand entity)
        {
            var brand = await _brandDal.GetByIdAsync(entity.BrandId);

            if (brand == null)
                throw new InvalidOperationException("Brand not found.");

            await ValidateBrandAsync(entity);

            brand.BrandName = entity.BrandName;
            brand.Country = entity.Country;
            brand.LogoUrl = entity.LogoUrl;
            brand.IsFeatured = entity.IsFeatured;
            brand.IsActive = entity.IsActive;

            await _brandDal.UpdateAsync(brand);
        }

        public async Task TDeleteAsync(int id)
        {
            var brand = await _brandDal.GetByIdAsync(id);

            if (brand == null)
                throw new InvalidOperationException("Brand not found.");

            brand.IsActive = false;

            await _brandDal.UpdateAsync(brand);
        }

        private async Task ValidateBrandAsync(Brand entity)
        {
            if (string.IsNullOrWhiteSpace(entity.BrandName))
                throw new InvalidOperationException("Enter a brand name.");

            entity.BrandName = entity.BrandName.Trim();

            if (entity.BrandName.Length < 2 ||
                entity.BrandName.Length > 100)
                throw new InvalidOperationException(
                    "The brand name must be between 2 and 100 characters.");

            bool exists = await _brandDal.ExistsByNameAsync(
                entity.BrandName, entity.BrandId);

            if (exists)
                throw new InvalidOperationException(
                    "This brand already exists.");
        }
    }
}