
using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Concrete;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework
{
    public class EfLocationDal :
        GenericRepository<Location>, ILocationDal
    {
        public EfLocationDal(CarolaContext context)
            : base(context)
        {
        }

        public async Task<bool> ExistsAsync(
            string locationName,
            string city,
            int excludedId = 0)
        {
            return await _context.Locations.AnyAsync(x =>
                x.LocationName == locationName &&
                x.City == city &&
                x.LocationId != excludedId);
        }

        public async Task<bool> HasActiveBranchesAsync(
            int locationId)
        {
            return await _context.Branches.AnyAsync(x =>
                x.LocationId == locationId &&
                x.IsActive);
        }
    }
}
