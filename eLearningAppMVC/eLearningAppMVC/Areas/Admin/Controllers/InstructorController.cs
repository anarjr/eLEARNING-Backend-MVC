using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Instructor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class InstructorController : Controller
{
    private readonly IInstructorService _instructorService;

    public InstructorController(IInstructorService instructorService)
    {
        _instructorService = instructorService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _instructorService.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();

        var instructor = await _instructorService.GetByIdAsync(id.Value, cancellationToken);
        if (instructor is null) return NotFound();

        var instructorVM = (await _instructorService.GetAllAsync(cancellationToken)).SingleOrDefault(item => item.Id == id.Value);
        if (instructorVM is null) return NotFound();

        return View(new InstructorDetailVM
        {
            Id = instructor.Id,
            FullName = instructor.FullName,
            Designation = instructor.Designation,
            ImageUrl = instructor.ImageUrl,
            FacebookUrl = instructor.FacebookUrl,
            TwitterUrl = instructor.TwitterUrl,
            InstagramUrl = instructor.InstagramUrl,
            CourseCount = instructorVM.CourseCount
        });
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new InstructorCreateVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(InstructorCreateVM request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(request);

        try
        {
            await _instructorService.CreateAsync(request, cancellationToken);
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

        var instructor = await _instructorService.GetByIdAsync(id.Value, cancellationToken);
        if (instructor is null) return NotFound();

        return View(new InstructorEditVM
        {
            Id = instructor.Id,
            FullName = instructor.FullName,
            Designation = instructor.Designation,
            FacebookUrl = instructor.FacebookUrl,
            TwitterUrl = instructor.TwitterUrl,
            InstagramUrl = instructor.InstagramUrl,
            CurrentImageUrl = instructor.ImageUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, InstructorEditVM request, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        if (id.Value != request.Id) return BadRequest();
        if (!ModelState.IsValid) return View(request);

        try
        {
            await _instructorService.EditAsync(request, cancellationToken);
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

        var instructor = await _instructorService.GetByIdAsync(id.Value, cancellationToken);
        if (instructor is null) return NotFound();

        var instructorVM = (await _instructorService.GetAllAsync(cancellationToken)).SingleOrDefault(item => item.Id == id.Value);
        if (instructorVM is null) return NotFound();
        ViewData["CourseCount"] = instructorVM.CourseCount;
        return View(instructor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();

        try
        {
            await _instructorService.DeleteAsync(id.Value, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var instructor = await _instructorService.GetByIdAsync(id.Value, cancellationToken);
            if (instructor is null) return NotFound();

            var instructorVM = (await _instructorService.GetAllAsync(cancellationToken)).SingleOrDefault(item => item.Id == id.Value);
            if (instructorVM is null) return NotFound();
            ViewData["CourseCount"] = instructorVM.CourseCount;
            return View("Delete", instructor);
        }
    }
}
