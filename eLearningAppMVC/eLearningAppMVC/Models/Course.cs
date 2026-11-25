using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Represents a course offered on the learning platform.</summary>
public class Course
{
    /// <summary>Gets or sets the course identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the course title.</summary>
    [Required, StringLength(250)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the course price.</summary>
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal Price { get; set; }

    /// <summary>Gets or sets the course rating from one to five stars.</summary>
    [Range(1, 5)]
    public int Rating { get; set; }

    /// <summary>Gets or sets the number of course reviews.</summary>
    [Range(0, int.MaxValue)]
    public int ReviewCount { get; set; }

    /// <summary>Gets or sets the image path relative to the web root.</summary>
    [Required, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the course duration in hours.</summary>
    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal DurationHours { get; set; }

    /// <summary>Gets or sets the number of enrolled students.</summary>
    [Range(0, int.MaxValue)]
    public int StudentCount { get; set; }

    /// <summary>Gets or sets the associated category identifier.</summary>
    public int CategoryId { get; set; }

    /// <summary>Gets or sets the associated category.</summary>
    public Category Category { get; set; } = null!;

    /// <summary>Gets or sets the instructor identifier.</summary>
    public int InstructorId { get; set; }

    /// <summary>Gets or sets the course instructor.</summary>
    public Instructor Instructor { get; set; } = null!;

    /// <summary>Gets or sets the date and time the course was created in UTC.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
