using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.Models;

namespace eLearningAppMVC.ViewModels.Shared;

/// <summary>Contains CMS data rendered in the shared site navigation and footer.</summary>
public sealed class SiteChromeViewModel
{
    /// <summary>Gets or sets the site's branding and contact settings.</summary>
    public SiteSetting? Settings { get; set; }
    /// <summary>Gets or sets ordered quick links.</summary>
    public IReadOnlyList<FooterLink> QuickLinks { get; set; } = Array.Empty<FooterLink>();
    /// <summary>Gets or sets ordered bottom-menu links.</summary>
    public IReadOnlyList<FooterLink> BottomLinks { get; set; } = Array.Empty<FooterLink>();
    /// <summary>Gets or sets ordered footer gallery images.</summary>
    public IReadOnlyList<GalleryImage> GalleryImages { get; set; } = Array.Empty<GalleryImage>();
}
