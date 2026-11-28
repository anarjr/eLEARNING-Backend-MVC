using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.SectionHeading;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class SectionHeadingController : Controller
{
    private readonly ISectionHeadingService _service;

    public SectionHeadingController(ISectionHeadingService service) => _service = service;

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
        var heading = await _service.GetByIdAsync(id.Value, cancellationToken);
        return heading is null ? NotFound() : View(heading);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new SectionHeadingFormVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(SectionHeadingFormVM request, CancellationToken cancellationToken)
    {
        ValidateSection(request.Section);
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
        var heading = await _service.GetByIdAsync(id.Value, cancellationToken);
        return heading is null ? NotFound() : View(ToViewModel(heading));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, SectionHeadingFormVM request, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        if (id.Value != request.Id) return BadRequest();
        ValidateSection(request.Section);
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
        var heading = await _service.GetByIdAsync(id.Value, cancellationToken);
        return heading is null ? NotFound() : View(heading);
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
            var heading = await _service.GetByIdAsync(id.Value, cancellationToken);
            return heading is null ? NotFound() : View("Delete", heading);
        }
    }

    private void ValidateSection(SectionType section)
    {
        if (!Enum.IsDefined(section))
        {
            ModelState.AddModelError(nameof(SectionHeadingFormVM.Section), "Select a valid section.");
        }
    }

    private static SectionHeadingFormVM ToViewModel(SectionHeading heading) => new()
    {
        Id = heading.Id,
        Section = heading.Section,
        SmallTitle = heading.SmallTitle,
        Title = heading.Title
    };
}
