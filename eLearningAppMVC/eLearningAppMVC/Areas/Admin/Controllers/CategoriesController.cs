using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages course categories in the administrator area.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class CategoriesController : Controller
{
    private const int PageSize = 10;
    private readonly ICategoryService _categoryService;

    /// <summary>Initializes the controller with the category service.</summary>
    /// <param name="categoryService">The category management service.</param>
    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>Displays a paged list of categories.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The category list page.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest();
        }

        return View(await _categoryService.GetPageAsync(page, PageSize, cancellationToken));
    }

    /// <summary>Displays category details and the number of assigned courses.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The details page or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _categoryService.GetCourseCountAsync(id, cancellationToken);
        return View(category);
    }

    /// <summary>Displays the category creation form.</summary>
    /// <returns>The category creation form.</returns>
    [HttpGet]
    public IActionResult Create() => View(new CreateCategoryViewModel());

    /// <summary>Validates and creates a category with its image.</summary>
    /// <param name="model">The submitted category values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The category list or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCategoryViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = new Category { Name = model.Name.Trim(), Order = model.Order };
        await _categoryService.CreateAsync(category, model.Image!, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Displays the category edit form.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The edit form or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(id, cancellationToken);
        return category is null ? NotFound() : View(ToEditViewModel(category));
    }

    /// <summary>Updates category details and optionally replaces its image.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="model">The submitted category values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The category list, the form with errors, or a not-found response.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditCategoryViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = new Category { Id = model.Id, Name = model.Name.Trim(), Order = model.Order };
        return await _categoryService.UpdateAsync(category, model.Image, cancellationToken)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    /// <summary>Displays the category deletion confirmation.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The confirmation page or a not-found response.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _categoryService.GetCourseCountAsync(id, cancellationToken);
        return View(category);
    }

    /// <summary>Deletes a category only when no courses are assigned to it.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The category list, a blocked confirmation page, or not found.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var deleted = await _categoryService.DeleteAsync(id, cancellationToken);
        if (deleted)
        {
            return RedirectToAction(nameof(Index));
        }

        var category = await _categoryService.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _categoryService.GetCourseCountAsync(id, cancellationToken);
        ModelState.AddModelError(string.Empty, "This category cannot be deleted while courses are assigned to it.");
        return View("Delete", category);
    }

    private static EditCategoryViewModel ToEditViewModel(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Order = category.Order,
        CurrentImageUrl = category.ImageUrl
    };
}
