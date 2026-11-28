using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Courses;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Controllers;

/// <summary>Displays the public course catalog and course information pages.</summary>
public sealed class CoursesController : Controller
{
    private const int PageSize = 9;
    private const int MaximumSearchLength = 100;
    private readonly ICourseService _courseService;

    /// <summary>Initializes the public courses controller.</summary>
    /// <param name="courseService">The service used to retrieve courses and categories.</param>
    public CoursesController(ICourseService courseService) => _courseService = courseService;

    /// <summary>Displays a paged, optionally filtered course catalog.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="categoryId">An optional category identifier.</param>
    /// <param name="searchTerm">An optional course title search term.</param>
    /// <param name="cancellationToken">A token that can cancel database queries.</param>
    /// <returns>The catalog page or not found for an unknown category.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int? categoryId = null, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        if (page < 1 || categoryId is <= 0 || searchTerm?.Length > MaximumSearchLength)
        {
            return BadRequest();
        }

        var categories = await _courseService.GetCategoriesAsync(cancellationToken);
        if (categoryId.HasValue && !categories.Any(category => category.Id == categoryId.Value))
        {
            return NotFound();
        }

        searchTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();
        var courses = await _courseService.GetCatalogPageAsync(page, PageSize, categoryId, searchTerm, cancellationToken);
        return View(new CourseCatalogViewModel
        {
            Courses = courses,
            Categories = categories,
            CategoryId = categoryId,
            SearchTerm = searchTerm
        });
    }

    /// <summary>Displays a course's public details.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The course details page or not found.</returns>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var course = await _courseService.GetByIdAsync(id, cancellationToken);
        return course is null ? NotFound() : View(course);
    }
}
