using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Stores the single site's branding, contact, and newsletter settings.</summary>
public class SiteSetting
{
    /// <summary>Gets or sets the site settings identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the site name displayed in the navbar.</summary>
    [Required, StringLength(150)]
    public string SiteName { get; set; } = string.Empty;

    /// <summary>Gets or sets the site's contact address.</summary>
    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;

    /// <summary>Gets or sets the site's contact phone number.</summary>
    [Required, StringLength(50)]
    public string Phone { get; set; } = string.Empty;

    /// <summary>Gets or sets the site's contact email address.</summary>
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the site's Twitter URL.</summary>
    [StringLength(500)]
    public string? TwitterUrl { get; set; }

    /// <summary>Gets or sets the site's Facebook URL.</summary>
    [StringLength(500)]
    public string? FacebookUrl { get; set; }

    /// <summary>Gets or sets the site's YouTube URL.</summary>
    [StringLength(500)]
    public string? YouTubeUrl { get; set; }

    /// <summary>Gets or sets the site's LinkedIn URL.</summary>
    [StringLength(500)]
    public string? LinkedInUrl { get; set; }

    /// <summary>Gets or sets the text displayed above the newsletter form.</summary>
    [Required, StringLength(1000)]
    public string NewsletterText { get; set; } = string.Empty;

    /// <summary>Gets or sets the site's copyright text.</summary>
    [Required, StringLength(300)]
    public string CopyrightText { get; set; } = string.Empty;
}
