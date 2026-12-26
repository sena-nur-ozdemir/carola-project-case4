using Carola.BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Carola.WebUI.ViewComponents;

public class CarReviewsViewComponent : ViewComponent
{
    private readonly ICarReviewService _reviews;

    public CarReviewsViewComponent(ICarReviewService reviews) => _reviews = reviews;

    public async Task<IViewComponentResult> InvokeAsync(int carId) =>
        View(await _reviews.TGetApprovedAsync(carId));
}
