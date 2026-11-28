using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.HeroSlide;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages hero slides in the administrator area.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class HeroSlideController : Controller
{
    private const int PageSize = 10;
    private readonly IHeroSlideService _heroSlideService;

    /// <summary>Initializes the controller with the hero slide service.</summary>
    /// <param name="heroSlideService">The service used to manage hero slides.</param>
    public HeroSlideController(IHeroSlideService heroSlideService)
    {
        _heroSlideService = heroSlideService;
    }

    /// <summary>Displays a paged list of hero slides.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The hero slide list page.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest();
        }

        var slides = await _heroSlideService.GetPageAsync(page, PageSize, cancellationToken);
        return View(slides);
    }

    /// <summary>Displays one hero slide.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The details page or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var slide = await _heroSlideService.GetByIdAsync(id, cancellationToken);
        return slide is null ? NotFound() : View(slide);
    }

    /// <summary>Displays the hero slide creation form.</summary>
    /// <returns>The creation form.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create()
    {
        return View(new HeroSlideCreateVM());
    }

    /// <summary>Validates and creates a hero slide.</summary>
    /// <param name="model">The submitted slide values and image.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The slide list after creation or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(HeroSlideCreateVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var slide = new HeroSlide
        {
            SubTitle = model.SubTitle,
            Title = model.Title,
            Description = model.Description,
            PrimaryButtonText = model.PrimaryButtonText,
            PrimaryButtonLink = model.PrimaryButtonLink,
            SecondaryButtonText = model.SecondaryButtonText,
            SecondaryButtonLink = model.SecondaryButtonLink,
            Order = model.Order
        };

        try
        {
            await _heroSlideService.CreateAsync(slide, model.Image!, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays the form for editing a hero slide.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The edit form or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var slide = await _heroSlideService.GetByIdAsync(id, cancellationToken);
        return slide is null ? NotFound() : View(ToEditViewModel(slide));
    }

    /// <summary>Validates and saves edits to a hero slide.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="model">The submitted slide values and optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The slide list after saving, the edit form with validation errors, or not found.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int id, HeroSlideEditVM model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var slide = new HeroSlide
        {
            Id = model.Id,
            SubTitle = model.SubTitle,
            Title = model.Title,
            Description = model.Description,
            PrimaryButtonText = model.PrimaryButtonText,
            PrimaryButtonLink = model.PrimaryButtonLink,
            SecondaryButtonText = model.SecondaryButtonText,
            SecondaryButtonLink = model.SecondaryButtonLink,
            Order = model.Order
        };

        try
        {
            var updated = await _heroSlideService.UpdateAsync(slide, model.Image, cancellationToken);
            return updated ? RedirectToAction(nameof(Index)) : NotFound();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays a confirmation page for deleting a hero slide.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The delete confirmation or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var slide = await _heroSlideService.GetByIdAsync(id, cancellationToken);
        return slide is null ? NotFound() : View(slide);
    }

    /// <summary>Deletes a confirmed hero slide.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The slide list or a not-found response.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var deleted = await _heroSlideService.DeleteAsync(id, cancellationToken);
        return deleted ? RedirectToAction(nameof(Index)) : NotFound();
    }

    private static HeroSlideEditVM ToEditViewModel(HeroSlide slide)
    {
        return new HeroSlideEditVM
        {
            Id = slide.Id,
            SubTitle = slide.SubTitle,
            Title = slide.Title,
            Description = slide.Description,
            PrimaryButtonText = slide.PrimaryButtonText,
            PrimaryButtonLink = slide.PrimaryButtonLink,
            SecondaryButtonText = slide.SecondaryButtonText,
            SecondaryButtonLink = slide.SecondaryButtonLink,
            Order = slide.Order,
            CurrentImageUrl = slide.ImageUrl
        };
    }
}
