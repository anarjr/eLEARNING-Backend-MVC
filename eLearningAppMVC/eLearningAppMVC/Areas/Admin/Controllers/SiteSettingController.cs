using eLearningAppMVC.Models;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.SiteSetting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Edits the single site's branding and footer settings.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class SiteSettingController : Controller
{
    private readonly ISiteSettingService _service;
    /// <summary>Initializes the controller.</summary>
    /// <param name="service">The site settings service.</param>
    public SiteSettingController(ISiteSettingService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public IActionResult Index() => RedirectToAction(nameof(Edit));

    /// <summary>Displays the current site settings.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The edit page or not found if settings have not been seeded.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Edit(CancellationToken cancellationToken)
    {
        var settings = await _service.GetAsync(cancellationToken);
        return settings is null ? NotFound() : View(ToViewModel(settings));
    }

    /// <summary>Updates the site settings.</summary>
    /// <param name="model">The submitted site settings.</param>
    /// <param name="cancellationToken">A token that can cancel the save.</param>
    /// <returns>The edit form with errors or a redirect after saving.</returns>
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Edit(SiteSettingEditVM model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(model);
        var settings = new SiteSetting
        {
            Id = model.Id, SiteName = model.SiteName.Trim(), Address = model.Address.Trim(),
            Phone = model.Phone.Trim(), Email = model.Email.Trim(), TwitterUrl = Clean(model.TwitterUrl),
            FacebookUrl = Clean(model.FacebookUrl), YouTubeUrl = Clean(model.YouTubeUrl),
            LinkedInUrl = Clean(model.LinkedInUrl), NewsletterText = model.NewsletterText.Trim(),
            CopyrightText = model.CopyrightText.Trim()
        };
        try
        {
            return await _service.UpdateAsync(settings, cancellationToken) ? RedirectToAction(nameof(Edit)) : NotFound();
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    private static SiteSettingEditVM ToViewModel(SiteSetting setting) => new()
    {
        Id = setting.Id, SiteName = setting.SiteName, Address = setting.Address, Phone = setting.Phone,
        Email = setting.Email, TwitterUrl = setting.TwitterUrl, FacebookUrl = setting.FacebookUrl,
        YouTubeUrl = setting.YouTubeUrl, LinkedInUrl = setting.LinkedInUrl,
        NewsletterText = setting.NewsletterText, CopyrightText = setting.CopyrightText
    };

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
