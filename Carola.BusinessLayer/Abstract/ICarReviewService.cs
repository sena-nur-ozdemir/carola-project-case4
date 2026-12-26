using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Abstract;

public interface ICarReviewService
{
    Task<List<CarReview>> TGetForAdminAsync(int? carId);
    Task<List<CarReview>> TGetApprovedAsync(int carId);
    Task<CarReview?> TGetByIdAsync(int id);
    Task TInsertAsync(CarReview review);
    Task TUpdateAsync(CarReview review);
    Task<bool> TSetApprovalAsync(int id, bool approved);
    Task<bool> TDeleteDraftAsync(int id);
}
