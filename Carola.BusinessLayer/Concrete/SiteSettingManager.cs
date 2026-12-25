using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete;

public class SiteSettingManager : ISiteSettingService
{
    private readonly IGenericDal<SiteSetting> _settings;

    public SiteSettingManager(IGenericDal<SiteSetting> settings)
    {
        _settings = settings;
    }

    public async Task<SiteSetting?> TGetCurrentAsync()
    {
        var settings = await _settings.GetAllAsync();
        return settings.MaxBy(x => x.SiteSettingId);
    }
}
