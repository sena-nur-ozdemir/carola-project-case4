using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Concrete;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.EntityFramework;

public class EfCarReviewDal : GenericRepository<CarReview>, ICarReviewDal
{
    public EfCarReviewDal(CarolaContext context) : base(context) { }

    public Task<List<CarReview>> GetForAdminAsync(int? carId)
    {
        var reviews = _context.CarReviews.AsNoTracking();
        if (carId.HasValue)
            reviews = reviews.Where(x => x.CarId == carId.Value);

        return reviews.Include(x => x.Car).ThenInclude(x => x.Brand)
            .OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.CarReviewId)
            .ToListAsync();
    }

    public Task<List<CarReview>> GetApprovedAsync(int carId) =>
        _context.CarReviews.AsNoTracking()
            .Where(x => x.CarId == carId && x.IsApproved)
            .OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.CarReviewId)
            .ToListAsync();

    public async Task<bool> SetApprovalAsync(int id, bool approved) =>
        await _context.CarReviews.Where(x => x.CarReviewId == id)
            .ExecuteUpdateAsync(update => update.SetProperty(x => x.IsApproved, approved)) == 1;

    public async Task<bool> DeleteDraftAsync(int id) =>
        await _context.CarReviews.Where(x => x.CarReviewId == id && !x.IsApproved)
            .ExecuteDeleteAsync() == 1;
}
