using Carola.EntityLayer.Entities;

namespace Carola.DataAccessLayer.Abstract;

public interface ICarReviewDal : IGenericDal<CarReview>
{
    Task<List<CarReview>> GetForAdminAsync(int? carId);
    Task<List<CarReview>> GetApprovedAsync(int carId);
    Task<bool> SetApprovalAsync(int id, bool approved);
    Task<bool> DeleteDraftAsync(int id);
}
