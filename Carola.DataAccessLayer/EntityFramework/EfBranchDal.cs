using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Concrete;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework
{
    public class EfBranchDal :
        GenericRepository<Branch>, IBranchDal
    {
        public EfBranchDal(CarolaContext context)
            : base(context)
        {
        }

        public async Task<List<Branch>> GetAllWithLocationAsync()
        {
            return await _context.Branches
                .Include(x => x.Location)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(
            string branchName,
            int locationId,
            int excludedId = 0)
        {
            return await _context.Branches.AnyAsync(x =>
                x.BranchName == branchName &&
                x.LocationId == locationId &&
                x.BranchId != excludedId);
        }

        public async Task<bool> HasActiveCarsAsync(int branchId)
        {
            return await _context.Cars.AnyAsync(x =>
                x.BranchId == branchId &&
                x.IsActive);
        }
    }
}
