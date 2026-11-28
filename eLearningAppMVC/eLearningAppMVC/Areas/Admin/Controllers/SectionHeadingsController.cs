using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.SectionHeadings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages headings displayed above public site sections.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class SectionHeadingsController : Controller
{
    private const int PageSize = 10;
    private readonly ISectionHeadingService _service;
    /// <summary>Initializes the controller.</summary>
    /// <param name="service">The section heading service.</param>
    public SectionHeadingsController(ISectionHeadingService service) => _service = service;

    /// <summary>Displays a paged list of section headings.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The paged section headings.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1) return BadRequest();
        return View(await _service.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays one section heading.</summary>
    /// <param name="id">The heading identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The details page or not found.</returns>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var heading = await _service.GetByIdAsync(id, cancellationToken);
        return heading is null ? NotFound() : View(heading);
    }

    /// <summary>Displays the section heading creation form.</summary>
    /// <returns>The creation form.</returns>
    [HttpGet]
    public IActionResult Create() => View(new SectionHeadingFormViewModel());

    /// <summary>Creates a section heading.</summary>
    /// <param name="model">The submitted section heading values.</param>
    /// <param name="cancellationToken">A token that can cancel the save.</param>
    /// <returns>The list or the form with validation errors.</returns>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SectionHeadingFormViewModel model, CancellationToken cancellationToken)
    {
        ValidateSection(model.Section);
        if (!ModelState.IsValid) return View(model);
        await _service.CreateAsync(ToEntity(model), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Displays the section heading edit form.</summary>
    /// <param name="id">The heading identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The edit form or not found.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var heading = await _service.GetByIdAsync(id, cancellationToken);
        return heading is null ? NotFound() : View(ToViewModel(heading));
    }

    /// <summary>Updates an existing section heading.</summary>
    /// <param name="id">The heading identifier.</param>
    /// <param name="model">The submitted section heading values.</param>
    /// <param name="cancellationToken">A token that can cancel the save.</param>
    /// <returns>The list, an invalid form, or not found.</returns>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SectionHeadingFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        ValidateSection(model.Section);
        if (!ModelState.IsValid) return View(model);
        return await _service.UpdateAsync(ToEntity(model), cancellationToken) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    /// <summary>Displays a section heading deletion confirmation.</summary>
    /// <param name="id">The heading identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The confirmation or not found.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var heading = await _service.GetByIdAsync(id, cancellationToken);
        return heading is null ? NotFound() : View(heading);
    }

    /// <summary>Deletes a confirmed section heading.</summary>
    /// <param name="id">The heading identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The list or not found.</returns>
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken) =>
        await _service.DeleteAsync(id, cancellationToken) ? RedirectToAction(nameof(Index)) : NotFound();

    private void ValidateSection(SectionType section)
    {
        if (!Enum.IsDefined(section)) ModelState.AddModelError(nameof(SectionHeadingFormViewModel.Section), "Select a valid section.");
    }

    private static SectionHeading ToEntity(SectionHeadingFormViewModel model) => new()
    {
        Id = model.Id, Section = model.Section, SmallTitle = model.SmallTitle.Trim(), Title = model.Title.Trim()
    };

    private static SectionHeadingFormViewModel ToViewModel(SectionHeading heading) => new()
    {
        Id = heading.Id, Section = heading.Section, SmallTitle = heading.SmallTitle, Title = heading.Title
    };
}
