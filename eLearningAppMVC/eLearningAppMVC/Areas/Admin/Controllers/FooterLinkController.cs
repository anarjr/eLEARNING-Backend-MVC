using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.FooterLink;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class FooterLinkController : Controller
{
    private readonly IFooterLinkService _service;

    public FooterLinkController(IFooterLinkService service) => _service = service;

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
        var link = await _service.GetByIdAsync(id.Value, cancellationToken);
        return link is null ? NotFound() : View(link);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new FooterLinkFormVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(FooterLinkFormVM request, CancellationToken cancellationToken)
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
        var link = await _service.GetByIdAsync(id.Value, cancellationToken);
        return link is null ? NotFound() : View(ToViewModel(link));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, FooterLinkFormVM request, CancellationToken cancellationToken)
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
        var link = await _service.GetByIdAsync(id.Value, cancellationToken);
        return link is null ? NotFound() : View(link);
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
            var link = await _service.GetByIdAsync(id.Value, cancellationToken);
            return link is null ? NotFound() : View("Delete", link);
        }
    }

    private static FooterLinkFormVM ToViewModel(FooterLink link) => new()
    {
        Id = link.Id,
        Title = link.Title,
        Url = link.Url,
        Order = link.Order,
        Group = link.Group
    };
}
