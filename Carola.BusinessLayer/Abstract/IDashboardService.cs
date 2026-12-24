using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract;

public interface IDashboardService
{
    Task<DashboardSnapshot> TGetSnapshotAsync(CancellationToken cancellationToken = default);
}
