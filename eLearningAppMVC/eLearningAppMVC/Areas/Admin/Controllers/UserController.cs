using System.Security.Claims;
using eLearningAppMVC.Services;
using eLearningAppMVC.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Provides administrators with read-only user details and safe account deletion.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class UserController : Controller
{
    private const int PageSize = 10;
    private readonly IAdminUserService _userService;

    /// <summary>Initializes the controller with the administrative user service.</summary>
    /// <param name="userService">The service used to manage application users.</param>
    public UserController(IAdminUserService userService) => _userService = userService;

    /// <summary>Displays a paged list of registered users.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The user list page.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest();
        }

        return View(await _userService.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays an account's administrative details.</summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The user details or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(string id, CancellationToken cancellationToken)
    {
        var user = await _userService.GetDetailsAsync(id, cancellationToken);
        return user is null ? NotFound() : View(user);
    }

    /// <summary>Displays the confirmation page for deleting an account.</summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The confirmation page, forbidden for the signed-in user, or not found.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (IsCurrentUser(id))
        {
            return Forbid();
        }

        var user = await _userService.GetDetailsAsync(id, cancellationToken);
        return user is null ? NotFound() : View(user);
    }

    /// <summary>Deletes an account unless it is the signed-in user or the last administrator.</summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The user list, an updated confirmation page, or a not-found response.</returns>
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(string id, CancellationToken cancellationToken)
    {
        if (IsCurrentUser(id))
        {
            return Forbid();
        }

        var result = await _userService.DeleteAsync(id, cancellationToken);
        if (result == AdminUserDeleteResult.NotFound)
        {
            return NotFound();
        }

        if (result == AdminUserDeleteResult.LastAdministrator)
        {
            var user = await _userService.GetDetailsAsync(id, cancellationToken);
            if (user is null)
            {
                return NotFound();
            }

            ModelState.AddModelError(string.Empty, "The last administrator account cannot be deleted.");
            return View("Delete", user);
        }

        return RedirectToAction(nameof(Index));
    }

    private bool IsCurrentUser(string id) =>
        string.Equals(User.FindFirstValue(ClaimTypes.NameIdentifier), id, StringComparison.Ordinal);
}
