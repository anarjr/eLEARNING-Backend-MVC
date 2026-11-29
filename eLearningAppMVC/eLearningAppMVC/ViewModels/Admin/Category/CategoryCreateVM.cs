using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Category;

public sealed class CategoryCreateVM
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    public int Order { get; set; }

    [Required, AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
