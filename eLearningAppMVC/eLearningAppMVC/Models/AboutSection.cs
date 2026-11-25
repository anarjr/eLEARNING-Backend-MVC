using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Stores the single about section displayed on the public home page.</summary>
public class AboutSection
{
    /// <summary>Gets or sets the about section identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the small section heading.</summary>
    [Required, StringLength(150)]
    public string SectionTitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the main about section title.</summary>
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the first paragraph.</summary>
    [Required, StringLength(2000)]
    public string Paragraph1 { get; set; } = string.Empty;

    /// <summary>Gets or sets the second paragraph.</summary>
    [Required, StringLength(2000)]
    public string Paragraph2 { get; set; } = string.Empty;

    /// <summary>Gets or sets the image path relative to the web root.</summary>
    [Required, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the call-to-action button label.</summary>
    [Required, StringLength(100)]
    public string ButtonText { get; set; } = string.Empty;

    /// <summary>Gets or sets the call-to-action destination.</summary>
    [Required, StringLength(500)]
    public string ButtonLink { get; set; } = string.Empty;

    /// <summary>Gets or sets the about section feature list.</summary>
    public ICollection<AboutFeature> Features { get; set; } = new List<AboutFeature>();
}
