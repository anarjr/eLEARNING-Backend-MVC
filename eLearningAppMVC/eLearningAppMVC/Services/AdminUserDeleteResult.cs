namespace eLearningAppMVC.Services;

/// <summary>Describes the outcome of an administrator-requested user deletion.</summary>
public enum AdminUserDeleteResult
{
    /// <summary>The user was deleted successfully.</summary>
    Deleted,
    /// <summary>No user with the requested identifier exists.</summary>
    NotFound,
    /// <summary>The user is the last administrator and cannot be deleted.</summary>
    LastAdministrator
}
