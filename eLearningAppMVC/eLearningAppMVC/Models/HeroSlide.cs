using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Represents a slide displayed in the public home page hero carousel.</summary>
public class HeroSlide
{
    /// <summary>Gets or sets the slide identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the short slide subtitle.</summary>
    [Required, StringLength(150)]
    public string SubTitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the main slide title.</summary>
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the slide description.</summary>
    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the image path relative to the web root.</summary>
    [Required, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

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

    /// <summary>Gets or sets the display order of the slide.</summary>
    public int Order { get; set; }
}
