using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Testimonials;

/// <summary>Contains testimonial fields and its required image upload.</summary>
public sealed class CreateTestimonialViewModel
{
    /// <summary>Gets or sets the client's display name.</summary>
    [Required, StringLength(200)]
    public string ClientName { get; set; } = string.Empty;

    /// <summary>Gets or sets the client's profession.</summary>
    [Required, StringLength(150)]
    public string Profession { get; set; } = string.Empty;

    /// <summary>Gets or sets the testimonial message.</summary>
    [Required, StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    /// <summary>Gets or sets the required client image upload.</summary>
    [Required, AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
