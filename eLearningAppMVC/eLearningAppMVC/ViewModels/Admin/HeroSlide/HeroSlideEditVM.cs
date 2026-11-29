using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.HeroSlide;

public sealed class HeroSlideEditVM
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string SubTitle { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string PrimaryButtonText { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string PrimaryButtonLink { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string SecondaryButtonText { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string SecondaryButtonLink { get; set; } = string.Empty;

    public int Order { get; set; }

    public string CurrentImageUrl { get; set; } = string.Empty;

    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
