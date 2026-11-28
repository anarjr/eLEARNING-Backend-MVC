using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.GalleryImage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages images displayed in the public footer gallery.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class GalleryImageController : Controller
{
    private readonly IGalleryImageService _service;
    /// <summary>Initializes the controller.</summary>
    /// <param name="service">The gallery image service.</param>
    public GalleryImageController(IGalleryImageService service) => _service = service;

    /// <summary>Displays a paged list of gallery images.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The paged gallery images.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _service.GetAllAsync(cancellationToken));
    }

    /// <summary>Displays one gallery image.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The details page or not found.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var image = await _service.GetByIdAsync(id.Value, cancellationToken);
        return image is null ? NotFound() : View(image);
    }

    /// <summary>Displays the gallery image creation form.</summary>
    /// <returns>The creation form.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new GalleryImageCreateVM());

    /// <summary>Creates a gallery image.</summary>
    /// <param name="model">The submitted order and required image upload.</param>
    /// <param name="cancellationToken">A token that can cancel the upload.</param>
    /// <returns>The list or the form with validation errors.</returns>
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(GalleryImageCreateVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _service.CreateAsync(model, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays the gallery image edit form.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The edit form or not found.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var image = await _service.GetByIdAsync(id.Value, cancellationToken);
        return image is null ? NotFound() : View(new GalleryImageEditVM
        {
            Id = image.Id, Order = image.Order, CurrentImageUrl = image.ImageUrl
        });
    }

    /// <summary>Updates a gallery image and optionally replaces its file.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="model">The submitted image order and optional upload.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The list, an invalid form, or not found.</returns>
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, GalleryImageEditVM model, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        if (id.Value != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _service.EditAsync(model, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays a gallery image deletion confirmation.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The confirmation or not found.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var image = await _service.GetByIdAsync(id.Value, cancellationToken);
        return image is null ? NotFound() : View(image);
    }

    /// <summary>Deletes a confirmed gallery image.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The list or not found.</returns>
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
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
            var image = await _service.GetByIdAsync(id.Value, cancellationToken);
            return image is null ? NotFound() : View("Delete", image);
        }
    }
}
