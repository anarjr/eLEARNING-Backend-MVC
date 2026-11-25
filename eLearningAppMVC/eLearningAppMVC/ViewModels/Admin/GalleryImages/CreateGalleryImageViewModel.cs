using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.GalleryImages;

/// <summary>Contains gallery image creation values and required upload.</summary>
public sealed class CreateGalleryImageViewModel
{
    /// <summary>Gets or sets the display order.</summary>
    public int Order { get; set; }
    /// <summary>Gets or sets the required image file.</summary>
    [Required, AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)] public IFormFile? Image { get; set; }
}
