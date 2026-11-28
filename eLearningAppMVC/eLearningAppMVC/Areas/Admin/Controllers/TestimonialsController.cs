using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Testimonials;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages student testimonials in the administrator area.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class TestimonialsController : Controller
{
    private const int PageSize = 10;
    private readonly ITestimonialService _testimonialService;

    /// <summary>Initializes the controller with the testimonial service.</summary>
    /// <param name="testimonialService">The service used to manage testimonials.</param>
    public TestimonialsController(ITestimonialService testimonialService)
    {
        _testimonialService = testimonialService;
    }

    /// <summary>Displays a paged list of testimonials.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The testimonial list page.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest();
        }

        return View(await _testimonialService.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays a testimonial.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The details page or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var testimonial = await _testimonialService.GetByIdAsync(id, cancellationToken);
        return testimonial is null ? NotFound() : View(testimonial);
    }

    /// <summary>Displays the testimonial creation form.</summary>
    /// <returns>The creation form.</returns>
    [HttpGet]
    public IActionResult Create() => View(new CreateTestimonialViewModel());

    /// <summary>Creates a testimonial after validating its fields and image upload.</summary>
    /// <param name="model">The submitted testimonial values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The testimonial list or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTestimonialViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var testimonial = new Testimonial
        {
            ClientName = model.ClientName.Trim(),
            Profession = model.Profession.Trim(),
            Message = model.Message.Trim()
        };

        await _testimonialService.CreateAsync(testimonial, model.Image!, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Displays the testimonial edit form.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The edit form or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var testimonial = await _testimonialService.GetByIdAsync(id, cancellationToken);
        return testimonial is null ? NotFound() : View(ToEditViewModel(testimonial));
    }

    /// <summary>Updates testimonial content and optionally replaces its image.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="model">The submitted testimonial values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The testimonial list, the form with errors, or not found.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditTestimonialViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var testimonial = new Testimonial
        {
            Id = model.Id,
            ClientName = model.ClientName.Trim(),
            Profession = model.Profession.Trim(),
            Message = model.Message.Trim()
        };

        return await _testimonialService.UpdateAsync(testimonial, model.Image, cancellationToken)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    /// <summary>Displays the testimonial deletion confirmation.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The confirmation page or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var testimonial = await _testimonialService.GetByIdAsync(id, cancellationToken);
        return testimonial is null ? NotFound() : View(testimonial);
    }

    /// <summary>Deletes a confirmed testimonial.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The testimonial list or a not-found response.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        return await _testimonialService.DeleteAsync(id, cancellationToken)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    private static EditTestimonialViewModel ToEditViewModel(Testimonial testimonial) => new()
    {
        Id = testimonial.Id,
        ClientName = testimonial.ClientName,
        Profession = testimonial.Profession,
        Message = testimonial.Message,
        CurrentImageUrl = testimonial.ImageUrl
    };
}
