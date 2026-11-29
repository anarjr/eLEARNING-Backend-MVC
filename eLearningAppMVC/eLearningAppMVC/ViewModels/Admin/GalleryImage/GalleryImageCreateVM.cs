using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.GalleryImage;

public sealed class GalleryImageCreateVM
{
    public int Order { get; set; }
    [Required, AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)] public IFormFile? Image { get; set; }
}
