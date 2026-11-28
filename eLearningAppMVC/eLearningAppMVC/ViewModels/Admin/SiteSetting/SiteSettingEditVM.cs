using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.ViewModels.Admin.SiteSetting;

/// <summary>Contains editable site branding, contact, and newsletter settings.</summary>
public sealed class SiteSettingEditVM
{
    /// <summary>Gets or sets the settings identifier.</summary>
    public int Id { get; set; }
    /// <summary>Gets or sets the site name.</summary>
    [Required, StringLength(150)] public string SiteName { get; set; } = string.Empty;
    /// <summary>Gets or sets the contact address.</summary>
    [Required, StringLength(300)] public string Address { get; set; } = string.Empty;
    /// <summary>Gets or sets the contact phone.</summary>
    [Required, StringLength(50)] public string Phone { get; set; } = string.Empty;
    /// <summary>Gets or sets the contact email.</summary>
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = string.Empty;
    /// <summary>Gets or sets the Twitter URL.</summary>
    [Url, StringLength(500)] public string? TwitterUrl { get; set; }
    /// <summary>Gets or sets the Facebook URL.</summary>
    [Url, StringLength(500)] public string? FacebookUrl { get; set; }
    /// <summary>Gets or sets the YouTube URL.</summary>
    [Url, StringLength(500)] public string? YouTubeUrl { get; set; }
    /// <summary>Gets or sets the LinkedIn URL.</summary>
    [Url, StringLength(500)] public string? LinkedInUrl { get; set; }
    /// <summary>Gets or sets the newsletter text.</summary>
    [Required, StringLength(1000)] public string NewsletterText { get; set; } = string.Empty;
    /// <summary>Gets or sets the copyright text.</summary>
    [Required, StringLength(300)] public string CopyrightText { get; set; } = string.Empty;
}
