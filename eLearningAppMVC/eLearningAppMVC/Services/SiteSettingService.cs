using eLearningAppMVC.Data;
using eLearningAppMVC.Models;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.SiteSetting;

namespace eLearningAppMVC.Services;

public sealed class SiteSettingService : ISiteSettingService
{
    private readonly AppDbContext _dbContext;

    public SiteSettingService(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<SiteSetting?> GetAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SiteSettings.AsNoTracking().OrderBy(settings => settings.Id).FirstOrDefaultAsync(cancellationToken);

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
