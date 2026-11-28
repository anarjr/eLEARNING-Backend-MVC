using eLearningAppMVC.Models;

namespace eLearningAppMVC.ViewModels.UI;

public sealed class FooterVM
{
    public SiteSetting? Settings { get; set; }
    public IReadOnlyList<FooterLink> QuickLinks { get; set; } = Array.Empty<FooterLink>();
    public IReadOnlyList<FooterLink> BottomLinks { get; set; } = Array.Empty<FooterLink>();
    public IReadOnlyList<GalleryImage> GalleryImages { get; set; } = Array.Empty<GalleryImage>();
}
