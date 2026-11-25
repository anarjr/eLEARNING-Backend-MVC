namespace eLearningAppMVC.ViewModels.Admin.Users;

/// <summary>Contains account details shown to administrators.</summary>
public sealed class AdminUserDetailsViewModel
{
    /// <summary>Gets or sets the user identifier.</summary>
    public string Id { get; set; } = string.Empty;
    /// <summary>Gets or sets the user's full name.</summary>
    public string FullName { get; set; } = string.Empty;
    /// <summary>Gets or sets the user's email address.</summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>Gets or sets whether the email address is confirmed.</summary>
    public bool EmailConfirmed { get; set; }
    /// <summary>Gets or sets whether the account is currently locked out.</summary>
    public bool IsLockedOut { get; set; }
    /// <summary>Gets or sets the roles assigned to the user.</summary>
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
}
