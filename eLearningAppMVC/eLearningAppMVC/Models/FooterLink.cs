using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers.Enums;

namespace eLearningAppMVC.Models;

/// <summary>Represents a configurable link in the site footer.</summary>
public class FooterLink
{
    /// <summary>Gets or sets the footer link identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the link title.</summary>
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the link destination.</summary>
    [Required, StringLength(500)]
    public string Url { get; set; } = string.Empty;

    /// <summary>Gets or sets the link's display order within its group.</summary>
    public int Order { get; set; }

    /// <summary>Gets or sets the footer menu group containing this link.</summary>
    public FooterLinkGroup Group { get; set; }
}
