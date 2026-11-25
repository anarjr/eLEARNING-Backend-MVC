using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.Models;

/// <summary>Represents an email address subscribed to the site newsletter.</summary>
public class Subscriber
{
    /// <summary>Gets or sets the subscriber identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the subscriber's unique email address.</summary>
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the UTC date and time the subscription was created.</summary>
    public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
}
