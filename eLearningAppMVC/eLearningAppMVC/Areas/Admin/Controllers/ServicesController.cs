using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages the service cards displayed on the home page.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class ServicesController : Controller
{
    private const int PageSize = 10;
    private readonly IServiceCardService _serviceCardService;

    /// <summary>Initializes the controller with the service card service.</summary>
    /// <param name="serviceCardService">The service card management service.</param>
    public ServicesController(IServiceCardService serviceCardService)
    {
        _serviceCardService = serviceCardService;
    }

    /// <summary>Displays a paged list of service cards.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The service list page.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest();
        }

        return View(await _serviceCardService.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays service card details.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The details page or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var service = await _serviceCardService.GetByIdAsync(id, cancellationToken);
        return service is null ? NotFound() : View(service);
    }

    /// <summary>Displays the create service card form.</summary>
    /// <returns>The creation form.</returns>
    [HttpGet]
    public IActionResult Create() => View(new ServiceFormViewModel());

    /// <summary>Creates a service card after validation.</summary>
    /// <param name="model">The submitted service card values.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The service list or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _serviceCardService.CreateAsync(ToEntity(model), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Displays the edit service card form.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The edit form or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var service = await _serviceCardService.GetByIdAsync(id, cancellationToken);
        return service is null ? NotFound() : View(ToViewModel(service));
    }

    /// <summary>Updates a service card after validation.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="model">The submitted service card values.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The service list, the form with validation errors, or not found.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ServiceFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        return await _serviceCardService.UpdateAsync(ToEntity(model), cancellationToken)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    /// <summary>Displays the service card deletion confirmation.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The confirmation page or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var service = await _serviceCardService.GetByIdAsync(id, cancellationToken);
        return service is null ? NotFound() : View(service);
    }

    /// <summary>Deletes a confirmed service card.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The service list or a not-found response.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        return await _serviceCardService.DeleteAsync(id, cancellationToken)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    private static Models.Service ToEntity(ServiceFormViewModel model) => new()
    {
        Id = model.Id,
        Icon = model.Icon,
        Title = model.Title,
        Description = model.Description,
        Order = model.Order
    };

    private static ServiceFormViewModel ToViewModel(Models.Service service) => new()
    {
        Id = service.Id,
        Icon = service.Icon,
        Title = service.Title,
        Description = service.Description,
        Order = service.Order
    };
}
