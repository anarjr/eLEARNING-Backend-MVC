using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _categoryService.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
        if (category is null) return NotFound();

        var categoryVM = (await _categoryService.GetAllAsync(cancellationToken)).SingleOrDefault(item => item.Id == id.Value);
        if (categoryVM is null) return NotFound();

        return View(new CategoryDetailVM
        {
            Id = category.Id,
            Name = category.Name,
            ImageUrl = category.ImageUrl,
            Order = category.Order,
            CourseCount = categoryVM.CourseCount
        });
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new CategoryCreateVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(CategoryCreateVM request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(request);

        try
        {
            await _categoryService.CreateAsync(request, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
        if (category is null) return NotFound();

        return View(new CategoryEditVM
        {
            Id = category.Id,
            Name = category.Name,
            Order = category.Order,
            CurrentImageUrl = category.ImageUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, CategoryEditVM request, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        if (id.Value != request.Id) return BadRequest();
        if (!ModelState.IsValid) return View(request);

        try
        {
            await _categoryService.EditAsync(request, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(request);
        }
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
        if (category is null) return NotFound();

        var categoryVM = (await _categoryService.GetAllAsync(cancellationToken)).SingleOrDefault(item => item.Id == id.Value);
        if (categoryVM is null) return NotFound();
        ViewData["CourseCount"] = categoryVM.CourseCount;
        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();

        try
        {
            await _categoryService.DeleteAsync(id.Value, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var category = await _categoryService.GetByIdAsync(id.Value, cancellationToken);
            if (category is null) return NotFound();

            var categoryVM = (await _categoryService.GetAllAsync(cancellationToken)).SingleOrDefault(item => item.Id == id.Value);
            if (categoryVM is null) return NotFound();
            ViewData["CourseCount"] = categoryVM.CourseCount;
            return View("Delete", category);
        }
    }
}
