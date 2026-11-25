using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.ViewModels.Account;

/// <summary>Contains the values required to register a public user account.</summary>
public sealed class RegisterViewModel
{
    /// <summary>Gets or sets the user's full name.</summary>
    [Required, StringLength(150)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the user's email address.</summary>
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the new account password.</summary>
    [Required, DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Gets or sets the confirmation of the new account password.</summary>
    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The password and confirmation password do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
