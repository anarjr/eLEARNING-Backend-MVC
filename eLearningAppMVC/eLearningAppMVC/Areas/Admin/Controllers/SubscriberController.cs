using eLearningAppMVC.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages newsletter subscribers in the administrator area.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class SubscriberController : Controller
{
    private const int PageSize = 10;
    private readonly ISubscriberService _subscriberService;

    /// <summary>Initializes the controller with the subscriber service.</summary>
    /// <param name="subscriberService">The service used to manage subscribers.</param>
    public SubscriberController(ISubscriberService subscriberService) => _subscriberService = subscriberService;

    /// <summary>Displays a paged list of subscribers.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The subscriber list page.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest();
        }

        return View(await _subscriberService.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays a subscriber's details.</summary>
    /// <param name="id">The subscriber identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The details page or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var subscriber = await _subscriberService.GetByIdAsync(id, cancellationToken);
        return subscriber is null ? NotFound() : View(subscriber);
    }

    /// <summary>Displays the subscriber deletion confirmation.</summary>
    /// <param name="id">The subscriber identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The confirmation page or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var subscriber = await _subscriberService.GetByIdAsync(id, cancellationToken);
        return subscriber is null ? NotFound() : View(subscriber);
    }

    /// <summary>Deletes a confirmed subscriber.</summary>
    /// <param name="id">The subscriber identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The subscriber list or a not-found response.</returns>
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        return await _subscriberService.DeleteAsync(id, cancellationToken)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }
}
