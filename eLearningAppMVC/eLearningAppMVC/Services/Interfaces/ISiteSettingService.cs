using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.SiteSetting;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines operations for the single site settings record.</summary>
public interface ISiteSettingService
{
    /// <summary>Gets the site's settings.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The settings record, or null if it does not exist.</returns>
    Task<SiteSetting?> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Updates the site settings record.</summary>
    /// <param name="settings">The updated settings.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>Whether a settings record was found and updated.</returns>
    Task<bool> UpdateAsync(SiteSetting settings, CancellationToken cancellationToken = default);

    Task EditAsync(SiteSettingEditVM request, CancellationToken cancellationToken = default);
}
