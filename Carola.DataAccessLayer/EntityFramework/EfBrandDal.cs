using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Concrete;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework
{
    public class EfBrandDal : GenericRepository<Brand>, IBrandDal
    {
        public EfBrandDal(CarolaContext context)
            : base(context)
        {
        }

        public async Task<bool> ExistsByNameAsync(
            string brandName, int excludedId = 0)
        {
            return await _context.Brands.AnyAsync(x =>
                x.BrandName == brandName &&
                x.BrandId != excludedId);
        }
    }
}