using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.ViewModels.Admin.Services;

/// <summary>Contains the values used to create or edit a home page service card.</summary>
public sealed class ServiceFormViewModel
{
    /// <summary>Gets or sets the service identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the Font Awesome icon class.</summary>
    [Required, StringLength(100)]
    public string Icon { get; set; } = string.Empty;

    /// <summary>Gets or sets the service title.</summary>
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the service description.</summary>
    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the display order.</summary>
    public int Order { get; set; }
}
