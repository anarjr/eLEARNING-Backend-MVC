using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Categories;

/// <summary>Contains category fields and its required image upload.</summary>
public sealed class CreateCategoryViewModel
{
    /// <summary>Gets or sets the category name.</summary>
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the category display order.</summary>
    public int Order { get; set; }

    /// <summary>Gets or sets the required category image.</summary>
    [Required, AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
