using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Represents a student testimonial shown on public pages.</summary>
public class Testimonial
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

    /// <summary>Gets or sets the image path relative to the web root.</summary>
    [Required, StringLength(500)]
    public string ImageUrl { get; set; } = string.Empty;
}
