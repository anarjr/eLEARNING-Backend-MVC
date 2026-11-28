using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.ViewModels.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.Footer;

public sealed class FooterViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public FooterViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var cancellationToken = HttpContext.RequestAborted;
        var model = new FooterVM
        {
            Settings = await _context.SiteSettings.AsNoTracking()
                .OrderBy(settings => settings.Id)
                .FirstOrDefaultAsync(cancellationToken),
            QuickLinks = await _context.FooterLinks.AsNoTracking()
                .Where(link => link.Group == FooterLinkGroup.QuickLink)
                .OrderBy(link => link.Order)
                .ThenBy(link => link.Id)
                .ToListAsync(cancellationToken),
            BottomLinks = await _context.FooterLinks.AsNoTracking()
                .Where(link => link.Group == FooterLinkGroup.BottomMenu)
                .OrderBy(link => link.Order)
                .ThenBy(link => link.Id)
                .ToListAsync(cancellationToken),
            GalleryImages = await _context.GalleryImages.AsNoTracking()
                .OrderBy(image => image.Order)
                .ThenBy(image => image.Id)
                .Take(6)
                .ToListAsync(cancellationToken)
        };

        return View(model);
    }

    public static bool IsSafeLink(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsControl) || value.Contains('\\')) return false;
        if (value.StartsWith('#')) return true;
        if (value.StartsWith('/') && !value.StartsWith("//", StringComparison.Ordinal)) return true;
        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
