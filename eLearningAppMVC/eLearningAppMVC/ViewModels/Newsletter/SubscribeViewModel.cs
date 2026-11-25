using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.ViewModels.Newsletter;

/// <summary>Contains the email address submitted through the public newsletter form.</summary>
public sealed class SubscribeViewModel
{
    /// <summary>Gets or sets the email address to subscribe.</summary>
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;
}
