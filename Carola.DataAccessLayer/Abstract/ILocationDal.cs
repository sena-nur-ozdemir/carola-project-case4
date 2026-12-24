
using Carola.EntityLayer.Entities;

namespace Carola.DataAccessLayer.Abstract
{
    public interface ILocationDal : IGenericDal<Location>
    {
        Task<bool> ExistsAsync(
            string locationName,
            string city,
            int excludedId = 0);

        Task<bool> HasActiveBranchesAsync(int locationId);
    }
}
