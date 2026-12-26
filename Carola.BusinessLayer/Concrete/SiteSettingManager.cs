using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete;

public class SiteSettingManager : ISiteSettingService
{
    private readonly IGenericDal<SiteSetting> _settings;
    private SiteSetting? _current;
    private bool _loaded;

    public SiteSettingManager(IGenericDal<SiteSetting> settings)
    {
        _settings = settings;
    }

    public async Task<SiteSetting?> TGetCurrentAsync()
    {
        // Scoped to one request. The layout, slider and footer share the same read.
        if (!_loaded)
        {
            _current = (await _settings.GetAllAsync()).MaxBy(x => x.SiteSettingId);
            _loaded = true;
        }
        return _current;
    }

    public async Task TSaveAsync(SiteSetting settings)
    {
        var current = await TGetCurrentAsync();
        if (settings.SiteSettingId != (current?.SiteSettingId ?? 0))
            throw new InvalidOperationException("Site settings have changed. Refresh the page and try again.");

        settings.SiteName = settings.SiteName.Trim();
        if (settings.SiteName.Length is < 1 or > 80)
            throw new InvalidOperationException("Enter a site name of up to 80 characters.");

        if (current == null)
            await _settings.InsertAsync(settings);
        else
            await _settings.UpdateAsync(settings);
        _current = settings;
    }
}
