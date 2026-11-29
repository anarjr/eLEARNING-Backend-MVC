using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.ViewModels.Admin.SiteSetting;

public sealed class SiteSettingEditVM
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string SiteName { get; set; } = string.Empty;
    [Required, StringLength(300)] public string Address { get; set; } = string.Empty;
    [Required, StringLength(50)] public string Phone { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = string.Empty;
    [Url, StringLength(500)] public string? TwitterUrl { get; set; }
    [Url, StringLength(500)] public string? FacebookUrl { get; set; }
    [Url, StringLength(500)] public string? YouTubeUrl { get; set; }
    [Url, StringLength(500)] public string? LinkedInUrl { get; set; }
    [Required, StringLength(1000)] public string NewsletterText { get; set; } = string.Empty;
    [Required, StringLength(300)] public string CopyrightText { get; set; } = string.Empty;
}
