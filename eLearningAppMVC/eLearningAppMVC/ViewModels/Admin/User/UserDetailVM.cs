namespace eLearningAppMVC.ViewModels.Admin.User;

public sealed class UserDetailVM
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
    public bool IsLockedOut { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
}
