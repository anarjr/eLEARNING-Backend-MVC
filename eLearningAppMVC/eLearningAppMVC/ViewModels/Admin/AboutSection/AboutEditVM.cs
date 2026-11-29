using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.AboutSection;

public sealed class AboutEditVM
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string SectionTitle { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Paragraph1 { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Paragraph2 { get; set; } = string.Empty;

    public string CurrentImageUrl { get; set; } = string.Empty;

    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }

    [Required, StringLength(100)]
    public string ButtonText { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string ButtonLink { get; set; } = string.Empty;

    public List<AboutFeatureVM> Features { get; set; } = new();
}

public sealed class AboutFeatureVM
{
    public int Id { get; set; }

    [StringLength(200)]
    public string? Text { get; set; }

    public int Order { get; set; }

    public bool Delete { get; set; }
}
