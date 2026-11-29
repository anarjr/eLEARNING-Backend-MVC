using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.ViewModels.UI;

public sealed class NewsletterVM
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;
}
