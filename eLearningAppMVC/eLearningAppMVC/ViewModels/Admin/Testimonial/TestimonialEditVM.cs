using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Testimonial;

public sealed class TestimonialEditVM
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string ClientName { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Profession { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    public string CurrentImageUrl { get; set; } = string.Empty;

    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
