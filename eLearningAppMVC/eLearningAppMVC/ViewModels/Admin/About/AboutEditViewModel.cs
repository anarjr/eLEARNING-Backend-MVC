using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.About;

/// <summary>Contains about section content and its ordered feature items for editing.</summary>
public sealed class AboutEditViewModel
{
    /// <summary>Gets or sets the about section identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the short section title.</summary>
    [Required, StringLength(150)]
    public string SectionTitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the main title.</summary>
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the first paragraph.</summary>
    [Required, StringLength(2000)]
    public string Paragraph1 { get; set; } = string.Empty;

    /// <summary>Gets or sets the second paragraph.</summary>
    [Required, StringLength(2000)]
    public string Paragraph2 { get; set; } = string.Empty;

    /// <summary>Gets or sets the current image path.</summary>
    public string CurrentImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional replacement image.</summary>
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }

    /// <summary>Gets or sets the call-to-action label.</summary>
    [Required, StringLength(100)]
    public string ButtonText { get; set; } = string.Empty;

    /// <summary>Gets or sets the call-to-action destination.</summary>
    [Required, StringLength(500)]
    public string ButtonLink { get; set; } = string.Empty;

    /// <summary>Gets or sets the editable about feature items.</summary>
    public List<AboutFeatureItemViewModel> Features { get; set; } = new();
}

/// <summary>Contains an about feature item and whether it should be removed.</summary>
public sealed class AboutFeatureItemViewModel
{
    /// <summary>Gets or sets the feature identifier, or zero for a new feature.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the feature text.</summary>
    [StringLength(200)]
    public string? Text { get; set; }

    /// <summary>Gets or sets the feature display order.</summary>
    public int Order { get; set; }

    /// <summary>Gets or sets whether to remove this feature.</summary>
    public bool Delete { get; set; }
}
