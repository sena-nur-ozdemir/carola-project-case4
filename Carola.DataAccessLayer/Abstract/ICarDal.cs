using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;

namespace Carola.DataAccessLayer.Abstract
{
    public interface ICarDal : IGenericDal<Car>
    {
        Task<List<Car>> GetAllWithDetailsAsync();
        Task<CarSearchResult> SearchAsync(CarSearchQuery query);
        Task<Car?> GetPublicByIdAsync(int id);

        Task<bool> ExistsByPlateAsync(
            string plateNumber,
            int excludedId = 0);
    }
}
