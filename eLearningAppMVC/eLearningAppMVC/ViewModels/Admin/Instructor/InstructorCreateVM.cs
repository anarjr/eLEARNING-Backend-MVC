using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Instructor;

public sealed class InstructorCreateVM
{
    [Required, StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Designation { get; set; } = string.Empty;

    [StringLength(500), Url]
    public string? FacebookUrl { get; set; }

    [StringLength(500), Url]
    public string? TwitterUrl { get; set; }

    [StringLength(500), Url]
    public string? InstagramUrl { get; set; }

    [Required, AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
