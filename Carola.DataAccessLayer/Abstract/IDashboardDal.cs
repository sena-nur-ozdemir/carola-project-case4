using Carola.EntityLayer.Models;

namespace Carola.DataAccessLayer.Abstract;

public interface IDashboardDal
{
    Task<DashboardSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default);
}
