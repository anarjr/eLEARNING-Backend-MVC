using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Represents an instructor who teaches courses.</summary>
public class Instructor
{
    /// <summary>Gets or sets the instructor identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the instructor's full name.</summary>
    [Required, StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the instructor's designation.</summary>
    [Required, StringLength(150)]
    public string Designation { get; set; } = string.Empty;

    /// <summary>Gets or sets the image path relative to the web root.</summary>
    [Required, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the instructor's Facebook profile URL.</summary>
    [StringLength(500)]
    public string? FacebookUrl { get; set; }

    /// <summary>Gets or sets the instructor's Twitter profile URL.</summary>
    [StringLength(500)]
    public string? TwitterUrl { get; set; }

    /// <summary>Gets or sets the instructor's Instagram profile URL.</summary>
    [StringLength(500)]
    public string? InstagramUrl { get; set; }

    /// <summary>Gets or sets the courses taught by this instructor.</summary>
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
