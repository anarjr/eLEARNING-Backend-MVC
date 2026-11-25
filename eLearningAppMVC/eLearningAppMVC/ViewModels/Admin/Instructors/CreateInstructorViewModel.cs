using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Instructors;

/// <summary>Contains instructor fields and the required profile image upload.</summary>
public sealed class CreateInstructorViewModel
{
    /// <summary>Gets or sets the instructor's full name.</summary>
    [Required, StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the instructor's designation.</summary>
    [Required, StringLength(150)]
    public string Designation { get; set; } = string.Empty;

    /// <summary>Gets or sets the Facebook profile URL.</summary>
    [StringLength(500), Url]
    public string? FacebookUrl { get; set; }

    /// <summary>Gets or sets the Twitter profile URL.</summary>
    [StringLength(500), Url]
    public string? TwitterUrl { get; set; }

    /// <summary>Gets or sets the Instagram profile URL.</summary>
    [StringLength(500), Url]
    public string? InstagramUrl { get; set; }

    /// <summary>Gets or sets the required profile image.</summary>
    [Required, AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
