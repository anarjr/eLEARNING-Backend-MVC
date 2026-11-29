using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.SiteSetting;

namespace eLearningAppMVC.Services.Interfaces;

public interface ISiteSettingService
{
    Task<SiteSetting?> GetAsync(CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(SiteSetting settings, CancellationToken cancellationToken = default);

    Task EditAsync(SiteSettingEditVM request, CancellationToken cancellationToken = default);
}
