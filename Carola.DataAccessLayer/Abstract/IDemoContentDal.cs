using Carola.EntityLayer.Models;

namespace Carola.DataAccessLayer.Abstract;

public interface IDemoContentDal
{
    Task<PortfolioImageResult> ApplyPortfolioImagesAsync(CancellationToken cancellationToken = default);
    Task<DemoContentResult> AddMissingAsync(CancellationToken cancellationToken = default);
}
