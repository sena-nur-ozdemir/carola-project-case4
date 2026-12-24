using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete;

public sealed class DemoContentManager : IDemoContentService
{
    private readonly IDemoContentDal _dal;
    public DemoContentManager(IDemoContentDal dal) => _dal = dal;
    public Task<PortfolioImageResult> TApplyPortfolioImagesAsync(CancellationToken cancellationToken = default)
        => _dal.ApplyPortfolioImagesAsync(cancellationToken);
    public Task<DemoContentResult> TAddMissingAsync(CancellationToken cancellationToken = default)
        => _dal.AddMissingAsync(cancellationToken);
}
