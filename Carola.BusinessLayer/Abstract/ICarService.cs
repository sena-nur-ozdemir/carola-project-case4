using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract
{
    public interface ICarService : IGenericService<Car>
    {
        Task<CarSearchResult> TSearchAsync(CarSearchQuery query);
        Task<Car?> TGetPublicByIdAsync(int id);
    }
}
