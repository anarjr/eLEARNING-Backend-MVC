using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents;

/// <summary>Loads the database-managed content used by the shared public site chrome.</summary>
public sealed class SiteChromeViewComponent : ViewComponent
{
    private readonly AppDbContext _dbContext;

    /// <summary>Initializes the component.</summary>
    /// <param name="dbContext">The application database context.</param>
    public SiteChromeViewComponent(AppDbContext dbContext) => _dbContext = dbContext;

    /// <summary>Loads settings, footer links, and gallery images.</summary>
    /// <returns>The shared site chrome.</returns>
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var cancellationToken = HttpContext.RequestAborted;
        var settings = await _dbContext.SiteSettings.AsNoTracking().OrderBy(item => item.Id).FirstOrDefaultAsync(cancellationToken);
        var quickLinks = await _dbContext.FooterLinks.AsNoTracking().Where(link => link.Group == FooterLinkGroup.QuickLink)
            .OrderBy(link => link.Order).ThenBy(link => link.Id).ToListAsync(cancellationToken);
        var bottomLinks = await _dbContext.FooterLinks.AsNoTracking().Where(link => link.Group == FooterLinkGroup.BottomMenu)
            .OrderBy(link => link.Order).ThenBy(link => link.Id).ToListAsync(cancellationToken);
        var galleryImages = await _dbContext.GalleryImages.AsNoTracking().OrderBy(image => image.Order).ThenBy(image => image.Id)
            .Take(6).ToListAsync(cancellationToken);

        return View(new SiteChromeViewModel
        {
            Settings = settings,
            QuickLinks = quickLinks,
            BottomLinks = bottomLinks,
            GalleryImages = galleryImages
        });
    }

    /// <summary>Determines whether an administrator-configured link can be rendered as a safe href.</summary>
    /// <param name="value">The configured link destination.</param>
    /// <returns>True for local paths, fragments, and HTTP(S) URLs.</returns>
    public static bool IsSafeLink(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsControl) || value.Contains('\\')) return false;
        if (value.StartsWith('#')) return true;
        if (value.StartsWith('/') && !value.StartsWith("//", StringComparison.Ordinal)) return true;
        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
