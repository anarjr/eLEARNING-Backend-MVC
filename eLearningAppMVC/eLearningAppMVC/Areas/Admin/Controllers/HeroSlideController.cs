using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.HeroSlide;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class HeroSlideController : Controller
{
    private readonly IHeroSlideService _heroSlideService;

    public HeroSlideController(IHeroSlideService heroSlideService)
    {
        _heroSlideService = heroSlideService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _heroSlideService.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var slide = await _heroSlideService.GetByIdAsync(id.Value, cancellationToken);
        return slide is null ? NotFound() : View(slide);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create()
    {
        return View(new HeroSlideCreateVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(HeroSlideCreateVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _heroSlideService.CreateAsync(model, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var slide = await _heroSlideService.GetByIdAsync(id.Value, cancellationToken);
        return slide is null ? NotFound() : View(ToEditViewModel(slide));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, HeroSlideEditVM model, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        if (id.Value != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _heroSlideService.EditAsync(model, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var slide = await _heroSlideService.GetByIdAsync(id.Value, cancellationToken);
        return slide is null ? NotFound() : View(slide);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();

        try
        {
            await _heroSlideService.DeleteCheckedAsync(id.Value, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var slide = await _heroSlideService.GetByIdAsync(id.Value, cancellationToken);
            return slide is null ? NotFound() : View("Delete", slide);
        }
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
