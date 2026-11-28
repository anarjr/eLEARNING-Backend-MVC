using eLearningAppMVC.Data;
using eLearningAppMVC.Models;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.SiteSetting;

namespace eLearningAppMVC.Services;

/// <summary>Implements persistence operations for the single site settings record.</summary>
public sealed class SiteSettingService : ISiteSettingService
{
    private readonly AppDbContext _dbContext;

    /// <summary>Initializes the service with the application database context.</summary>
    /// <param name="dbContext">The application database context.</param>
    public SiteSettingService(AppDbContext dbContext) => _dbContext = dbContext;

    /// <summary>Gets the site's settings.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The settings record, or null if it does not exist.</returns>
    public Task<SiteSetting?> GetAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SiteSettings.AsNoTracking().OrderBy(settings => settings.Id).FirstOrDefaultAsync(cancellationToken);

    /// <summary>Updates the site settings record.</summary>
    /// <param name="settings">The updated settings.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>Whether a settings record was found and updated.</returns>
    public async Task<bool> UpdateAsync(SiteSetting settings, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.SiteSettings.SingleOrDefaultAsync(item => item.Id == settings.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        existing.SiteName = settings.SiteName;
        existing.Address = settings.Address;
        existing.Phone = settings.Phone;
        existing.Email = settings.Email;
        existing.TwitterUrl = settings.TwitterUrl;
        existing.FacebookUrl = settings.FacebookUrl;
        existing.YouTubeUrl = settings.YouTubeUrl;
        existing.LinkedInUrl = settings.LinkedInUrl;
        existing.NewsletterText = settings.NewsletterText;
        existing.CopyrightText = settings.CopyrightText;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task EditAsync(SiteSettingEditVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var updated = await UpdateAsync(new SiteSetting
        {
            Id = request.Id,
            SiteName = request.SiteName,
            Address = request.Address,
            Phone = request.Phone,
            Email = request.Email,
            TwitterUrl = request.TwitterUrl,
            FacebookUrl = request.FacebookUrl,
            YouTubeUrl = request.YouTubeUrl,
            LinkedInUrl = request.LinkedInUrl,
            NewsletterText = request.NewsletterText,
            CopyrightText = request.CopyrightText
        }, cancellationToken);
        if (!updated) throw new Exception("Site settings not found.");
    }
}
