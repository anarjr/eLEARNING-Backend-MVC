using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Categories;

/// <summary>Contains category fields and an optional replacement image.</summary>
public sealed class EditCategoryViewModel
{
    /// <summary>Gets or sets the category identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the category name.</summary>
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the category display order.</summary>
    public int Order { get; set; }

    /// <summary>Gets or sets the current category image path.</summary>
    public string CurrentImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets an optional replacement image.</summary>
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
