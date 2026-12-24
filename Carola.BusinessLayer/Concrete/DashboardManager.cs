using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete;

public sealed class DashboardManager : IDashboardService
{
    private readonly IDashboardDal _dal;
    public DashboardManager(IDashboardDal dal) => _dal = dal;

    public Task<DashboardSnapshot> TGetSnapshotAsync(CancellationToken cancellationToken = default)
        => _dal.GetSnapshotAsync(cancellationToken);
}
