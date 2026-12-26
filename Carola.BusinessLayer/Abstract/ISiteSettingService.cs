using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Abstract;

public interface ISiteSettingService
{
    Task<SiteSetting?> TGetCurrentAsync();
    Task TSaveAsync(SiteSetting settings);
}
