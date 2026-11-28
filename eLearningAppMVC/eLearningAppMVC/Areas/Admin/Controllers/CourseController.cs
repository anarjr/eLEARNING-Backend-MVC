using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages courses in the administrator area.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class CourseController : Controller
{
    private const int PageSize = 10;
    private readonly ICourseService _courseService;

    /// <summary>Initializes the controller with the course service.</summary>
    /// <param name="courseService">The service used to manage courses.</param>
    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    /// <summary>Displays a paged list of courses.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The course list page.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest();
        }

        return View(await _courseService.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays course details.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The course details page or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var course = await _courseService.GetByIdAsync(id.Value, cancellationToken);
        return course is null ? NotFound() : View(course);
    }

    /// <summary>Displays the course creation form.</summary>
    /// <param name="cancellationToken">A token that can cancel lookup queries.</param>
    /// <returns>The course creation form populated with available categories and instructors.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await PopulateLookupsAsync(null, null, cancellationToken);
        return View(new CourseFormVM());
    }

    /// <summary>Validates and creates a course with its required image.</summary>
    /// <param name="model">The submitted course values.</param>
    /// <param name="cancellationToken">A token that can cancel database and file operations.</param>
    /// <returns>The course list or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(CourseFormVM model, CancellationToken cancellationToken)
    {
        await ValidateLookupsAsync(model, cancellationToken);
        if (model.Image is null)
        {
            ModelState.AddModelError(nameof(model.Image), "A course image is required.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(model.CategoryId, model.InstructorId, cancellationToken);
            return View(model);
        }

        try
        {
            await _courseService.CreateAsync(model, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateLookupsAsync(model.CategoryId, model.InstructorId, cancellationToken);
            return View(model);
        }
    }

    /// <summary>Displays the course edit form.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel database and lookup queries.</param>
    /// <returns>The edit form or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var course = await _courseService.GetByIdAsync(id.Value, cancellationToken);
        if (course is null)
        {
            return NotFound();
        }

        await PopulateLookupsAsync(course.CategoryId, course.InstructorId, cancellationToken);
        return View(ToViewModel(course));
    }

    /// <summary>Validates and updates course information and an optional image.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="model">The submitted course values.</param>
    /// <param name="cancellationToken">A token that can cancel database and file operations.</param>
    /// <returns>The course list, the form with errors, or a not-found response.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CourseFormVM model, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        if (id.Value != model.Id)
        {
            return BadRequest();
        }

        await ValidateLookupsAsync(model, cancellationToken);
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(model.CategoryId, model.InstructorId, cancellationToken);
            return View(model);
        }

        try
        {
            await _courseService.EditAsync(model, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateLookupsAsync(model.CategoryId, model.InstructorId, cancellationToken);
            return View(model);
        }
    }

    /// <summary>Displays the course deletion confirmation.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The confirmation page or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var course = await _courseService.GetByIdAsync(id.Value, cancellationToken);
        return course is null ? NotFound() : View(course);
    }

    /// <summary>Deletes a confirmed course.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The course list or a not-found response.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();

        try
        {
            await _courseService.DeleteCheckedAsync(id.Value, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var course = await _courseService.GetByIdAsync(id.Value, cancellationToken);
            return course is null ? NotFound() : View("Delete", course);
        }
    }

    private async Task PopulateLookupsAsync(int? selectedCategoryId, int? selectedInstructorId, CancellationToken cancellationToken)
    {
        var categories = await _courseService.GetCategoriesAsync(cancellationToken);
        var instructors = await _courseService.GetInstructorsAsync(cancellationToken);

        ViewBag.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), selectedCategoryId);
        ViewBag.Instructors = new SelectList(instructors, nameof(Instructor.Id), nameof(Instructor.FullName), selectedInstructorId);
    }

    private async Task ValidateLookupsAsync(CourseFormVM model, CancellationToken cancellationToken)
    {
        var categories = await _courseService.GetCategoriesAsync(cancellationToken);
        if (!categories.Any(category => category.Id == model.CategoryId))
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Select a valid category.");
        }

        var instructors = await _courseService.GetInstructorsAsync(cancellationToken);
        if (!instructors.Any(instructor => instructor.Id == model.InstructorId))
        {
            ModelState.AddModelError(nameof(model.InstructorId), "Select a valid instructor.");
        }
    }

    private static CourseFormVM ToViewModel(Course course) => new()
    {
        Id = course.Id,
        Title = course.Title,
        Price = course.Price,
        Rating = course.Rating,
        ReviewCount = course.ReviewCount,
        DurationHours = course.DurationHours,
        StudentCount = course.StudentCount,
        CategoryId = course.CategoryId,
        InstructorId = course.InstructorId,
        CurrentImageUrl = course.ImageUrl
    };
}
