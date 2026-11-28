using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.AboutSection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Manages the single about section and its feature list.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class AboutController : Controller
{
    private readonly IAboutSectionService _aboutSectionService;

    /// <summary>Initializes the controller with the about section service.</summary>
    /// <param name="aboutSectionService">The service used to manage about content.</param>
    public AboutController(IAboutSectionService aboutSectionService)
    {
        _aboutSectionService = aboutSectionService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public IActionResult Index() => RedirectToAction(nameof(Edit));

    /// <summary>Displays the current about section and its features for editing.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The edit page or a not-found response.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Edit(CancellationToken cancellationToken)
    {
        var section = await _aboutSectionService.GetAsync(cancellationToken);
        return section is null ? NotFound() : View(ToViewModel(section));
    }

    /// <summary>Updates the about section, feature list, and optional image.</summary>
    /// <param name="model">The submitted about content and feature values.</param>
    /// <param name="cancellationToken">A token that can cancel the save operation.</param>
    /// <returns>The edit page with validation errors or a redirect after saving.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(AboutEditVM model, CancellationToken cancellationToken)
    {
        for (var index = 0; index < model.Features.Count; index++)
        {
            var feature = model.Features[index];
            if (!feature.Delete && (feature.Id > 0 || !string.IsNullOrWhiteSpace(feature.Text)) && string.IsNullOrWhiteSpace(feature.Text))
            {
                ModelState.AddModelError($"Features[{index}].Text", "Feature text is required unless the feature is removed.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var updated = await _aboutSectionService.UpdateAsync(model, cancellationToken);
            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Edit));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    private static AboutEditVM ToViewModel(AboutSection section)
    {
        return new AboutEditVM
        {
            Id = section.Id,
            SectionTitle = section.SectionTitle,
            Title = section.Title,
            Paragraph1 = section.Paragraph1,
            Paragraph2 = section.Paragraph2,
            CurrentImageUrl = section.ImageUrl,
            ButtonText = section.ButtonText,
            ButtonLink = section.ButtonLink,
            Features = section.Features.Select(feature => new AboutFeatureVM
            {
                Id = feature.Id,
                Text = feature.Text,
                Order = feature.Order
            }).ToList()
        };
    }
}
