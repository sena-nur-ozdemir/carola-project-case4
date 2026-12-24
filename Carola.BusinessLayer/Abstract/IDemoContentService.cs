using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract;

public interface IDemoContentService
{
    Task<PortfolioImageResult> TApplyPortfolioImagesAsync(CancellationToken cancellationToken = default);
    Task<DemoContentResult> TAddMissingAsync(CancellationToken cancellationToken = default);
}
