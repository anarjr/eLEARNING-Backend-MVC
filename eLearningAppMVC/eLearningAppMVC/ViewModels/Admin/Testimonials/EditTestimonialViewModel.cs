using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Testimonials;

/// <summary>Contains testimonial fields and an optional replacement image.</summary>
public sealed class EditTestimonialViewModel
{
    /// <summary>Gets or sets the testimonial identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the client's display name.</summary>
    [Required, StringLength(200)]
    public string ClientName { get; set; } = string.Empty;

    /// <summary>Gets or sets the client's profession.</summary>
    [Required, StringLength(150)]
    public string Profession { get; set; } = string.Empty;

    /// <summary>Gets or sets the testimonial message.</summary>
    [Required, StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    /// <summary>Gets or sets the current client image path.</summary>
    public string CurrentImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets an optional replacement client image.</summary>
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
