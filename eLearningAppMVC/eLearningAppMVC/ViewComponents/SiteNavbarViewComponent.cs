using eLearningAppMVC.Data;
using eLearningAppMVC.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents;

/// <summary>Loads the site name used by the shared public navigation.</summary>
public sealed class SiteNavbarViewComponent : ViewComponent
{
    private readonly AppDbContext _dbContext;

    /// <summary>Initializes the component.</summary>
    /// <param name="dbContext">The application database context.</param>
    public SiteNavbarViewComponent(AppDbContext dbContext) => _dbContext = dbContext;

    /// <summary>Loads site branding for the public navigation.</summary>
    /// <returns>The navigation component.</returns>
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await _dbContext.SiteSettings.AsNoTracking().OrderBy(item => item.Id)
            .FirstOrDefaultAsync(HttpContext.RequestAborted);
        return View(new SiteChromeViewModel { Settings = settings });
    }
}
