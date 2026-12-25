using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Abstract;

public interface ISiteSettingService
{
    Task<SiteSetting?> TGetCurrentAsync();
}
