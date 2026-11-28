using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages course categories in the administrator area.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class CategoryController : Controller
{
    private const int PageSize = 10;
    private readonly ICategoryService _categoryService;

    /// <summary>Initializes the controller with the category service.</summary>
    /// <param name="categoryService">The category management service.</param>
    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>Displays a paged list of categories.</summary>
    /// <param name="page">The one-based page number.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The category list page.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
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
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _categoryService.GetCourseCountAsync(id.Value, cancellationToken);
        return View(category);
    }

    /// <summary>Displays the category creation form.</summary>
    /// <returns>The category creation form.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new CategoryCreateVM());

    /// <summary>Validates and creates a category with its image.</summary>
    /// <param name="model">The submitted category values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The category list or the form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(CategoryCreateVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = new Category { Name = model.Name.Trim(), Order = model.Order };
        try
        {
            await _categoryService.CreateAsync(category, model.Image!, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays the category edit form.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The edit form or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
        return category is null ? NotFound() : View(ToEditViewModel(category));
    }

    /// <summary>Updates category details and optionally replaces its image.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="model">The submitted category values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The category list, the form with errors, or a not-found response.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CategoryEditVM model, CancellationToken cancellationToken)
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

        var category = new Category { Id = model.Id, Name = model.Name.Trim(), Order = model.Order };
        try
        {
            return await _categoryService.UpdateAsync(category, model.Image, cancellationToken)
                ? RedirectToAction(nameof(Index))
                : NotFound();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    /// <summary>Displays the category deletion confirmation.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The confirmation page or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _categoryService.GetCourseCountAsync(id.Value, cancellationToken);
        return View(category);
    }

    /// <summary>Deletes a category only when no courses are assigned to it.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The category list, a blocked confirmation page, or not found.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var deleted = await _categoryService.DeleteAsync(id.Value, cancellationToken);
        if (deleted)
        {
            return RedirectToAction(nameof(Index));
        }

        var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        ViewData["CourseCount"] = await _categoryService.GetCourseCountAsync(id.Value, cancellationToken);
        ModelState.AddModelError(string.Empty, "This category cannot be deleted while courses are assigned to it.");
        return View("Delete", category);
    }

    private static CategoryEditVM ToEditViewModel(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Order = category.Order,
        CurrentImageUrl = category.ImageUrl
    };
}
