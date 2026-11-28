using Microsoft.AspNetCore.Identity;

namespace eLearningAppMVC.Models;

public class AppUser : IdentityUser
{
    public string FullName { get; set; }
}
