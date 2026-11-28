using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Instructor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages course instructors in the administrator area.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class InstructorController : Controller
{
    private const int PageSize = 10;
    private readonly IInstructorService _instructorService;

    /// <summary>Initializes the controller with the instructor service.</summary>
    /// <param name="instructorService">The instructor management service.</param>
    public InstructorController(IInstructorService instructorService)
    {
        _instructorService = instructorService;
    }

    /// <summary>Displays a paged list of instructors.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The instructor list page.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest();
        }

        return View(await _instructorService.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays instructor details and the number of courses they teach.</summary>
    /// <param name="id">The instructor identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The instructor details or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var instructor = await _instructorService.GetByIdAsync(id, cancellationToken);
        if (instructor is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _instructorService.GetCourseCountAsync(id, cancellationToken);
        return View(instructor);
    }

    /// <summary>Displays the instructor creation form.</summary>
    /// <returns>The instructor creation form.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new InstructorCreateVM());

    /// <summary>Validates and creates an instructor with their image.</summary>
    /// <param name="model">The submitted instructor values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The instructor list or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(InstructorCreateVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var instructor = new Instructor
        {
            FullName = model.FullName.Trim(),
            Designation = model.Designation.Trim(),
            FacebookUrl = NormalizeUrl(model.FacebookUrl),
            TwitterUrl = NormalizeUrl(model.TwitterUrl),
            InstagramUrl = NormalizeUrl(model.InstagramUrl)
        };

        try
        {
            await _instructorService.CreateAsync(instructor, model.Image!, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays the instructor edit form.</summary>
    /// <param name="id">The instructor identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The instructor edit form or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var instructor = await _instructorService.GetByIdAsync(id, cancellationToken);
        return instructor is null ? NotFound() : View(ToEditViewModel(instructor));
    }

    /// <summary>Updates instructor information and optionally replaces the image.</summary>
    /// <param name="id">The instructor identifier.</param>
    /// <param name="model">The submitted instructor values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The instructor list, the form with validation errors, or not found.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int id, InstructorEditVM model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var instructor = new Instructor
        {
            Id = model.Id,
            FullName = model.FullName.Trim(),
            Designation = model.Designation.Trim(),
            FacebookUrl = NormalizeUrl(model.FacebookUrl),
            TwitterUrl = NormalizeUrl(model.TwitterUrl),
            InstagramUrl = NormalizeUrl(model.InstagramUrl)
        };

        try
        {
            return await _instructorService.UpdateAsync(instructor, model.Image, cancellationToken)
                ? RedirectToAction(nameof(Index))
                : NotFound();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays the instructor deletion confirmation.</summary>
    /// <param name="id">The instructor identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The confirmation page or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var instructor = await _instructorService.GetByIdAsync(id, cancellationToken);
        if (instructor is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _instructorService.GetCourseCountAsync(id, cancellationToken);
        return View(instructor);
    }

    /// <summary>Deletes an instructor only when no courses reference them.</summary>
    /// <param name="id">The instructor identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The instructor list, a blocked confirmation page, or not found.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        if (await _instructorService.DeleteAsync(id, cancellationToken))
        {
            return RedirectToAction(nameof(Index));
        }

        var instructor = await _instructorService.GetByIdAsync(id, cancellationToken);
        if (instructor is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _instructorService.GetCourseCountAsync(id, cancellationToken);
        ModelState.AddModelError(string.Empty, "This instructor cannot be deleted while courses are assigned to them.");
        return View("Delete", instructor);
    }

    private static InstructorEditVM ToEditViewModel(Instructor instructor) => new()
    {
        Id = instructor.Id,
        FullName = instructor.FullName,
        Designation = instructor.Designation,
        FacebookUrl = instructor.FacebookUrl,
        TwitterUrl = instructor.TwitterUrl,
        InstagramUrl = instructor.InstagramUrl,
        CurrentImageUrl = instructor.ImageUrl
    };

    private static string? NormalizeUrl(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
