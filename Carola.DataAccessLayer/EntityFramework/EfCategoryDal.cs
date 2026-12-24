using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Concrete;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework
{
    public class EfCategoryDal : GenericRepository<Category>, ICategoryDal
    {
        public EfCategoryDal(CarolaContext context)
            : base(context)
        {
        }

        public async Task<bool> ExistsByNameAsync(
            string categoryName, int excludedId = 0)
        {
            return await _context.Categories.AnyAsync(x =>
                x.CategoryName == categoryName &&
                x.CategoryId != excludedId);
        }
    }
}
