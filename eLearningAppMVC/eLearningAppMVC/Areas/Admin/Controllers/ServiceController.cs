using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class ServiceController : Controller
{
    private readonly IServiceCardService _service;

    public ServiceController(IServiceCardService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _service.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var service = await _service.GetByIdAsync(id.Value, cancellationToken);
        return service is null ? NotFound() : View(service);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new ServiceFormVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(ServiceFormVM request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(request);

        try
        {
            await _service.CreateAsync(request, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var service = await _service.GetByIdAsync(id.Value, cancellationToken);
        return service is null ? NotFound() : View(ToViewModel(service));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, ServiceFormVM request, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        if (id.Value != request.Id) return BadRequest();
        if (!ModelState.IsValid) return View(request);

        try
        {
            await _service.EditAsync(request, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var service = await _service.GetByIdAsync(id.Value, cancellationToken);
        return service is null ? NotFound() : View(service);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();

        try
        {
            await _service.DeleteCheckedAsync(id.Value, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var service = await _service.GetByIdAsync(id.Value, cancellationToken);
            return service is null ? NotFound() : View("Delete", service);
        }
    }

    private static ServiceFormVM ToViewModel(Models.Service service) => new()
    {
        Id = service.Id,
        Icon = service.Icon,
        Title = service.Title,
        Description = service.Description,
        Order = service.Order
    };
}
