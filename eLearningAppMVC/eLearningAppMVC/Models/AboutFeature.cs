using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Represents an item in the about section's feature list.</summary>
public class AboutFeature
{
    /// <summary>Gets or sets the feature identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the displayed feature text.</summary>
    [Required, StringLength(200)]
    public string Text { get; set; } = string.Empty;

    /// <summary>Gets or sets the feature's display order.</summary>
    public int Order { get; set; }

    /// <summary>Gets or sets the owning about section identifier.</summary>
    public int AboutSectionId { get; set; }

    /// <summary>Gets or sets the owning about section.</summary>
    public AboutSection AboutSection { get; set; } = null!;
}
