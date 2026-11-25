using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace eLearningAppMVC.Models;

/// <summary>Represents an application user with a display name.</summary>
public class AppUser : IdentityUser
{
    /// <summary>Gets or sets the user's full name.</summary>
    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;
}
