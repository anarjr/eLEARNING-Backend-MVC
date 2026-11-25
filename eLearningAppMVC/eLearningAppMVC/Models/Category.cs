using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Represents a course category and its courses.</summary>
public class Category
{
    /// <summary>Gets or sets the category identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the category name.</summary>
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the image path relative to the web root.</summary>
    [Required, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the category display order.</summary>
    public int Order { get; set; }

    /// <summary>Gets or sets the courses assigned to this category.</summary>
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
