using Carola.EntityLayer.Entities;

namespace Carola.DataAccessLayer.Abstract
{
    public interface IBrandDal : IGenericDal<Brand>
    {
        Task<bool> ExistsByNameAsync(
            string brandName, int excludedId = 0);
    }
}