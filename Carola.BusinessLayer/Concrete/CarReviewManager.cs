using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete;

public class CarReviewManager : ICarReviewService
{
    private readonly ICarReviewDal _reviews;
    private readonly ICarDal _cars;

    public CarReviewManager(ICarReviewDal reviews, ICarDal cars)
    {
        _reviews = reviews;
        _cars = cars;
    }

    public Task<List<CarReview>> TGetForAdminAsync(int? carId) => _reviews.GetForAdminAsync(carId);
    public Task<List<CarReview>> TGetApprovedAsync(int carId) => _reviews.GetApprovedAsync(carId);
    public Task<CarReview?> TGetByIdAsync(int id) => _reviews.GetByIdAsync(id);

    public async Task TInsertAsync(CarReview review)
    {
        var draft = new CarReview();
        await ApplyChangesAsync(draft, review);
        await _reviews.InsertAsync(draft);
    }

    public async Task TUpdateAsync(CarReview review)
    {
        var current = await _reviews.GetByIdAsync(review.CarReviewId)
            ?? throw new InvalidOperationException("The review no longer exists.");
        await ApplyChangesAsync(current, review);
        await _reviews.UpdateAsync(current);
    }

    public Task<bool> TSetApprovalAsync(int id, bool approved) => _reviews.SetApprovalAsync(id, approved);
    public Task<bool> TDeleteDraftAsync(int id) => _reviews.DeleteDraftAsync(id);

    private async Task ApplyChangesAsync(CarReview draft, CarReview input)
    {
        if (input.Rating is < 1 or > 5)
            throw new InvalidOperationException("Choose a rating between 1 and 5.");
        if (string.IsNullOrWhiteSpace(input.CustomerName) || input.CustomerName.Length > 100)
            throw new InvalidOperationException("Enter a reviewer name of up to 100 characters.");
        if (string.IsNullOrWhiteSpace(input.Comment) || input.Comment.Length > 1000)
            throw new InvalidOperationException("Enter a comment of up to 1,000 characters.");
        if (await _cars.GetByIdAsync(input.CarId) == null)
            throw new InvalidOperationException("Select an existing car.");

        draft.CarId = input.CarId;
        draft.CustomerName = input.CustomerName.Trim();
        draft.Comment = input.Comment.Trim();
        draft.Rating = input.Rating;
        draft.IsApproved = false;
    }
}
