using Carola.EntityLayer.Entities;

namespace Carola.DataAccessLayer.Abstract
{
    public interface IBranchDal : IGenericDal<Branch>
    {
        Task<List<Branch>> GetAllWithLocationAsync();

        Task<bool> ExistsAsync(
            string branchName,
            int locationId,
            int excludedId = 0);

        Task<bool> HasActiveCarsAsync(int branchId);
    }
}
