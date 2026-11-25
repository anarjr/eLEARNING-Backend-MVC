using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Represents an image displayed in the site footer gallery.</summary>
public class GalleryImage
{
    /// <summary>Gets or sets the gallery image identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the image path relative to the web root.</summary>
    [Required, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the image's display order.</summary>
    public int Order { get; set; }
}
