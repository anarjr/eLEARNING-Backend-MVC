using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Testimonial;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class TestimonialController : Controller
{
    private readonly ITestimonialService _testimonialService;

    public TestimonialController(ITestimonialService testimonialService)
    {
        _testimonialService = testimonialService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _testimonialService.GetAllAsync(cancellationToken));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();

        var testimonial = await _testimonialService.GetByIdAsync(id.Value, cancellationToken);
        if (testimonial is null) return NotFound();

        return View(new TestimonialDetailVM
        {
            Id = testimonial.Id,
            ClientName = testimonial.ClientName,
            Profession = testimonial.Profession,
            Message = testimonial.Message,
            ImageUrl = testimonial.ImageUrl
        });
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public IActionResult Create() => View(new TestimonialCreateVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Create(TestimonialCreateVM request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(request);

        try
        {
            await _testimonialService.CreateAsync(request, cancellationToken);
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

        var testimonial = await _testimonialService.GetByIdAsync(id.Value, cancellationToken);
        if (testimonial is null) return NotFound();

        return View(new TestimonialEditVM
        {
            Id = testimonial.Id,
            ClientName = testimonial.ClientName,
            Profession = testimonial.Profession,
            Message = testimonial.Message,
            CurrentImageUrl = testimonial.ImageUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(int? id, TestimonialEditVM request, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();
        if (id.Value != request.Id) return BadRequest();
        if (!ModelState.IsValid) return View(request);

        try
        {
            await _testimonialService.EditAsync(request, cancellationToken);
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

        var testimonial = await _testimonialService.GetByIdAsync(id.Value, cancellationToken);
        return testimonial is null ? NotFound() : View(testimonial);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return BadRequest();

        try
        {
            await _testimonialService.DeleteAsync(id.Value, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var testimonial = await _testimonialService.GetByIdAsync(id.Value, cancellationToken);
            return testimonial is null ? NotFound() : View("Delete", testimonial);
        }
    }
}
