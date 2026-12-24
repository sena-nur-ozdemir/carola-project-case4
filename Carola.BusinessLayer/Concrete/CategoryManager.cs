
using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;

        public CategoryManager(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public async Task<List<Category>> TGetAllAsync()
        {
            return await _categoryDal.GetAllAsync();
        }

        public async Task<Category?> TGetByIdAsync(int id)
        {
            return await _categoryDal.GetByIdAsync(id);
        }

        public async Task TInsertAsync(Category entity)
        {
            await ValidateCategoryAsync(entity);

            entity.IsActive = true;

            await _categoryDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Category entity)
        {
            var category = await _categoryDal
                .GetByIdAsync(entity.CategoryId);

            if (category == null)
                throw new InvalidOperationException(
                    "Kategori bulunamadı.");

            await ValidateCategoryAsync(entity);

            category.CategoryName = entity.CategoryName;
            category.ImageUrl = entity.ImageUrl;
            category.IsActive = entity.IsActive;

            await _categoryDal.UpdateAsync(category);
        }

        public async Task TDeleteAsync(int id)
        {
            var category = await _categoryDal.GetByIdAsync(id);

            if (category == null)
                throw new InvalidOperationException(
                    "Kategori bulunamadı.");

            category.IsActive = false;

            await _categoryDal.UpdateAsync(category);
        }

        private async Task ValidateCategoryAsync(Category entity)
        {
            if (string.IsNullOrWhiteSpace(entity.CategoryName))
                throw new InvalidOperationException(
                    "Kategori adı boş olamaz.");

            entity.CategoryName = entity.CategoryName.Trim();

            if (entity.CategoryName.Length < 2 ||
                entity.CategoryName.Length > 100)
                throw new InvalidOperationException(
                    "Kategori adı 2-100 karakter arasında olmalıdır.");

            bool exists = await _categoryDal.ExistsByNameAsync(
                entity.CategoryName, entity.CategoryId);

            if (exists)
                throw new InvalidOperationException(
                    "Bu kategori zaten mevcut.");
        }
    }
}
