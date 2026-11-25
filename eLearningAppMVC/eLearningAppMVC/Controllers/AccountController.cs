using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Controllers;

/// <summary>Provides account registration, login, and logout actions.</summary>
[AllowAnonymous]
public sealed class AccountController : Controller
{
    private const string UserRole = "User";
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    /// <summary>Initializes the account controller with ASP.NET Core Identity services.</summary>
    /// <param name="userManager">The user manager.</param>
    /// <param name="signInManager">The sign-in manager.</param>
    /// <param name="roleManager">The role manager.</param>
    public AccountController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    /// <summary>Displays the registration form.</summary>
    /// <returns>The registration page or the home page for an authenticated user.</returns>
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel());
    }

    /// <summary>Creates a user account, assigns the User role, and signs the user in.</summary>
    /// <param name="model">The submitted registration values.</param>
    /// <returns>The home page after successful registration, or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await _roleManager.RoleExistsAsync(UserRole))
        {
            ModelState.AddModelError(string.Empty, "Registration is temporarily unavailable. Please try again later.");
            return View(model);
        }

        var user = new AppUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName.Trim()
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            AddIdentityErrors(createResult);
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, UserRole);
        if (!roleResult.Succeeded)
        {
            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
            {
                var cleanupErrors = string.Join("; ", deleteResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Failed to roll back a user registration after role assignment failed: {cleanupErrors}");
            }

            AddIdentityErrors(roleResult);
            return View(model);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    /// <summary>Displays the login form.</summary>
    /// <param name="returnUrl">An optional local destination to open after login.</param>
    /// <returns>The login page or the requested local destination for an authenticated user.</returns>
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    /// <summary>Authenticates a user using the submitted credentials.</summary>
    /// <param name="model">The submitted login values.</param>
    /// <param name="returnUrl">An optional local destination to open after login.</param>
    /// <returns>The requested local page after login, or the login page with an error.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return RedirectToLocal(returnUrl);
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "This account is temporarily locked. Please try again later.");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(model);
    }

    /// <summary>Signs out the current user.</summary>
    /// <returns>The public home page after signing out.</returns>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    /// <summary>Adds Identity operation errors to the model state.</summary>
    /// <param name="result">The failed Identity operation result.</param>
    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }

    /// <summary>Redirects only to a local URL and otherwise returns to the home page.</summary>
    /// <param name="returnUrl">The untrusted requested return URL.</param>
    /// <returns>A local redirect result.</returns>
    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home");
    }
}
