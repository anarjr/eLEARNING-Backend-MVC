using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Courses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages courses in the administrator area.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class CoursesController : Controller
{
    private const int PageSize = 10;
    private readonly ICourseService _courseService;

    /// <summary>Initializes the controller with the course service.</summary>
    /// <param name="courseService">The service used to manage courses.</param>
    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    /// <summary>Displays a paged list of courses.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The course list page.</returns>
    [HttpGet]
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
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var course = await _courseService.GetByIdAsync(id, cancellationToken);
        return course is null ? NotFound() : View(course);
    }

    /// <summary>Displays the course creation form.</summary>
    /// <param name="cancellationToken">A token that can cancel lookup queries.</param>
    /// <returns>The course creation form populated with available categories and instructors.</returns>
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await PopulateLookupsAsync(null, null, cancellationToken);
        return View(new CourseFormViewModel());
    }

    /// <summary>Validates and creates a course with its required image.</summary>
    /// <param name="model">The submitted course values.</param>
    /// <param name="cancellationToken">A token that can cancel database and file operations.</param>
    /// <returns>The course list or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseFormViewModel model, CancellationToken cancellationToken)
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

        var course = ToEntity(model);
        await _courseService.CreateAsync(course, model.Image!, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Displays the course edit form.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel database and lookup queries.</param>
    /// <returns>The edit form or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var course = await _courseService.GetByIdAsync(id, cancellationToken);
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
    public async Task<IActionResult> Edit(int id, CourseFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        await ValidateLookupsAsync(model, cancellationToken);
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(model.CategoryId, model.InstructorId, cancellationToken);
            return View(model);
        }

        return await _courseService.UpdateAsync(ToEntity(model), model.Image, cancellationToken)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    /// <summary>Displays the course deletion confirmation.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The confirmation page or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var course = await _courseService.GetByIdAsync(id, cancellationToken);
        return course is null ? NotFound() : View(course);
    }

    /// <summary>Deletes a confirmed course.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The course list or a not-found response.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        return await _courseService.DeleteAsync(id, cancellationToken)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    private async Task PopulateLookupsAsync(int? selectedCategoryId, int? selectedInstructorId, CancellationToken cancellationToken)
    {
        var categories = await _courseService.GetCategoriesAsync(cancellationToken);
        var instructors = await _courseService.GetInstructorsAsync(cancellationToken);

        ViewBag.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), selectedCategoryId);
        ViewBag.Instructors = new SelectList(instructors, nameof(Instructor.Id), nameof(Instructor.FullName), selectedInstructorId);
    }

    private async Task ValidateLookupsAsync(CourseFormViewModel model, CancellationToken cancellationToken)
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

    private static Course ToEntity(CourseFormViewModel model) => new()
    {
        Id = model.Id,
        Title = model.Title.Trim(),
        Price = model.Price,
        Rating = model.Rating,
        ReviewCount = model.ReviewCount,
        DurationHours = model.DurationHours,
        StudentCount = model.StudentCount,
        CategoryId = model.CategoryId,
        InstructorId = model.InstructorId
    };

    private static CourseFormViewModel ToViewModel(Course course) => new()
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
