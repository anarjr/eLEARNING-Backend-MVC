using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.GalleryImage;

public sealed class GalleryImageEditVM
{
    public int Id { get; set; }
    public int Order { get; set; }
    public string CurrentImageUrl { get; set; } = string.Empty;
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)] public IFormFile? Image { get; set; }
}
