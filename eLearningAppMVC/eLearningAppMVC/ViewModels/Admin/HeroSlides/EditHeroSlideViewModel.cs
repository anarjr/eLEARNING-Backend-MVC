using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.HeroSlides;

/// <summary>Contains editable hero slide fields and an optional replacement image.</summary>
public sealed class EditHeroSlideViewModel
{
    /// <summary>Gets or sets the slide identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the slide subtitle.</summary>
    [Required, StringLength(150)]
    public string SubTitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the slide title.</summary>
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the slide description.</summary>
    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the primary button label.</summary>
    [Required, StringLength(100)]
    public string PrimaryButtonText { get; set; } = string.Empty;

    /// <summary>Gets or sets the primary button destination.</summary>
    [Required, StringLength(500)]
    public string PrimaryButtonLink { get; set; } = string.Empty;

    /// <summary>Gets or sets the secondary button label.</summary>
    [Required, StringLength(100)]
    public string SecondaryButtonText { get; set; } = string.Empty;

    /// <summary>Gets or sets the secondary button destination.</summary>
    [Required, StringLength(500)]
    public string SecondaryButtonLink { get; set; } = string.Empty;

    /// <summary>Gets or sets the slide display order.</summary>
    public int Order { get; set; }

    /// <summary>Gets or sets the image path currently used by the slide.</summary>
    public string CurrentImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets an optional replacement image upload.</summary>
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
