using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.GalleryImages;

/// <summary>Contains gallery image edit values and optional file replacement.</summary>
public sealed class EditGalleryImageViewModel
{
    /// <summary>Gets or sets the gallery image identifier.</summary>
    public int Id { get; set; }
    /// <summary>Gets or sets the display order.</summary>
    public int Order { get; set; }
    /// <summary>Gets or sets the existing image path.</summary>
    public string CurrentImageUrl { get; set; } = string.Empty;
    /// <summary>Gets or sets the optional replacement image file.</summary>
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)] public IFormFile? Image { get; set; }
}
