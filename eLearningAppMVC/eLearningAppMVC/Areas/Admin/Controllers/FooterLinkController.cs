using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.FooterLink;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages quick links and bottom-menu links in the site footer.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class FooterLinkController : Controller
{
    private const int PageSize = 10;
    private readonly IFooterLinkService _service;
    /// <summary>Initializes the controller.</summary>
    /// <param name="service">The footer link service.</param>
    public FooterLinkController(IFooterLinkService service) => _service = service;

    /// <summary>Displays a paged list of footer links.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The paged footer links.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1) return BadRequest();
        return View(await _service.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays the details of a footer link.</summary>
    /// <param name="id">The link identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The details page or not found.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var link = await _service.GetByIdAsync(id, cancellationToken);
        return link is null ? NotFound() : View(link);
    }

    /// <summary>Displays the footer link creation form.</summary>
    /// <returns>The creation form.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new FooterLinkFormVM());

    /// <summary>Creates a footer link.</summary>
    /// <param name="model">The submitted footer link values.</param>
    /// <param name="cancellationToken">A token that can cancel the save.</param>
    /// <returns>The list or the form with validation errors.</returns>
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(FooterLinkFormVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _service.CreateAsync(ToEntity(model), cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays the footer link edit form.</summary>
    /// <param name="id">The link identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The edit form or not found.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var link = await _service.GetByIdAsync(id, cancellationToken);
        return link is null ? NotFound() : View(ToViewModel(link));
    }

    /// <summary>Updates an existing footer link.</summary>
    /// <param name="id">The link identifier.</param>
    /// <param name="model">The submitted footer link values.</param>
    /// <param name="cancellationToken">A token that can cancel the save.</param>
    /// <returns>The list, an invalid form, or not found.</returns>
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int id, FooterLinkFormVM model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        try
        {
            return await _service.UpdateAsync(ToEntity(model), cancellationToken) ? RedirectToAction(nameof(Index)) : NotFound();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays a footer link deletion confirmation.</summary>
    /// <param name="id">The link identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The confirmation or not found.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var link = await _service.GetByIdAsync(id, cancellationToken);
        return link is null ? NotFound() : View(link);
    }

    /// <summary>Deletes a confirmed footer link.</summary>
    /// <param name="id">The link identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The list or not found.</returns>
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        return await _service.DeleteAsync(id, cancellationToken) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    private static FooterLink ToEntity(FooterLinkFormVM model) => new()
    {
        Id = model.Id, Title = model.Title.Trim(), Url = model.Url.Trim(), Order = model.Order, Group = model.Group
    };

    private static FooterLinkFormVM ToViewModel(FooterLink link) => new()
    {
        Id = link.Id, Title = link.Title, Url = link.Url, Order = link.Order, Group = link.Group
    };
}
