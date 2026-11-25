using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers.Enums;

namespace eLearningAppMVC.Models;

/// <summary>Stores the heading content for a public page section.</summary>
public class SectionHeading
{
    /// <summary>Gets or sets the section heading identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the public section represented by this heading.</summary>
    public SectionType Section { get; set; }

    /// <summary>Gets or sets the small heading displayed above the title.</summary>
    [Required, StringLength(150)]
    public string SmallTitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the main section title.</summary>
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;
}
