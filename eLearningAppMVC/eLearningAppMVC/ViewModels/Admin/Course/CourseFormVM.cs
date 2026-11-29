using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Course;

public sealed class CourseFormVM
{
    public int Id { get; set; }

    [Required, StringLength(250)]
    public string Title { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal Price { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Range(0, int.MaxValue)]
    public int ReviewCount { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal DurationHours { get; set; }

    [Range(0, int.MaxValue)]
    public int StudentCount { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Instructor")]
    public int InstructorId { get; set; }

    public string? CurrentImageUrl { get; set; }

    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
