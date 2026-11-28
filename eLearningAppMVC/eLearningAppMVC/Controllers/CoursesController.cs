using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.UI;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Controllers;

public sealed class CoursesController : Controller
{
    private const int PageSize = 9;
    private const int MaximumSearchLength = 100;
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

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
        var coursePage = await _courseService.GetCatalogPageAsync(page, PageSize, categoryId, searchTerm, cancellationToken);

        return View(new CoursesPageVM
        {
            Courses = coursePage,
            Categories = categories,
            CategoryId = categoryId,
            SearchTerm = searchTerm
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id, CancellationToken cancellationToken)
    {
        if (id is null || id <= 0)
        {
            return BadRequest();
        }

        var course = await _courseService.GetByIdAsync(id.Value, cancellationToken);
        return course is null ? NotFound() : View(course);
    }
}
