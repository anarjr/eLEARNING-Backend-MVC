namespace eLearningAppMVC.ViewModels.Admin.Users;

/// <summary>Contains the account fields displayed in the administrator user list.</summary>
public sealed class AdminUserListItemViewModel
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
}
