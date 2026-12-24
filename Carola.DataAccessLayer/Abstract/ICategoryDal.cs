using Carola.EntityLayer.Entities;

namespace Carola.DataAccessLayer.Abstract
{
    public interface ICategoryDal : IGenericDal<Category>
    {
        Task<bool> ExistsByNameAsync(
            string categoryName, int excludedId = 0);
    }
}
