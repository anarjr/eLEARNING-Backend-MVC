using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Instructors;

/// <summary>Contains instructor fields and an optional replacement profile image.</summary>
public sealed class EditInstructorViewModel
{
    /// <summary>Gets or sets the instructor identifier.</summary>
    public int Id { get; set; }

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

    /// <summary>Gets or sets the current profile image path.</summary>
    public string CurrentImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets an optional replacement profile image.</summary>
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
