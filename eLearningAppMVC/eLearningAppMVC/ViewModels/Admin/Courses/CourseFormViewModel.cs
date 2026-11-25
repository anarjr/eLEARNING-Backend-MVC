using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.ViewModels.Admin.Courses;

/// <summary>Contains course fields and the optional image replacement upload.</summary>
public sealed class CourseFormViewModel
{
    /// <summary>Gets or sets the course identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the course title.</summary>
    [Required, StringLength(250)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the course price.</summary>
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal Price { get; set; }

    /// <summary>Gets or sets the course star rating, from one to five.</summary>
    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    /// <summary>Gets or sets the number of course reviews.</summary>
    [Range(0, int.MaxValue)]
    public int ReviewCount { get; set; }

    /// <summary>Gets or sets the course duration in hours.</summary>
    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal DurationHours { get; set; }

    /// <summary>Gets or sets the number of enrolled students.</summary>
    [Range(0, int.MaxValue)]
    public int StudentCount { get; set; }

    /// <summary>Gets or sets the selected category identifier.</summary>
    [Range(1, int.MaxValue)]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    /// <summary>Gets or sets the selected instructor identifier.</summary>
    [Range(1, int.MaxValue)]
    [Display(Name = "Instructor")]
    public int InstructorId { get; set; }

    /// <summary>Gets or sets the current course image path.</summary>
    public string? CurrentImageUrl { get; set; }

    /// <summary>Gets or sets the optional image upload or replacement.</summary>
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp"), MaxFileSize(2)]
    public IFormFile? Image { get; set; }
}
