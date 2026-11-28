using System.Security.Claims;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class UserController : Controller
{
    private readonly IAdminUserService _service;

    public UserController(IAdminUserService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _service.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(string? id, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
        var user = await _service.GetDetailsAsync(id, cancellationToken);
        return user is null ? NotFound() : View(user);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(string? id, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
        if (IsCurrentUser(id)) return Forbid();

        var user = await _service.GetDetailsAsync(id, cancellationToken);
        return user is null ? NotFound() : View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(string? id, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
        if (IsCurrentUser(id)) return Forbid();

        try
        {
            await _service.DeleteCheckedAsync(id, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var user = await _service.GetDetailsAsync(id, cancellationToken);
            return user is null ? NotFound() : View("Delete", user);
        }
    }

    private bool IsCurrentUser(string id) =>
        string.Equals(User.FindFirstValue(ClaimTypes.NameIdentifier), id, StringComparison.Ordinal);
}
