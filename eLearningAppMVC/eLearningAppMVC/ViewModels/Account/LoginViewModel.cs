using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.ViewModels.Account;

/// <summary>Contains the values required to sign in to a user account.</summary>
public sealed class LoginViewModel
{
    /// <summary>Gets or sets the account email address.</summary>
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the account password.</summary>
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Gets or sets whether to keep the authentication session persistent.</summary>
    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}
