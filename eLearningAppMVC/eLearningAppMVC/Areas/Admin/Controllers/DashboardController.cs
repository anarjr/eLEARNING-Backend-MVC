using eLearningAppMVC.Data;
using eLearningAppMVC.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.Areas.Admin.Controllers;

/// <summary>Displays administrative dashboard totals.</summary>
[Area("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public sealed class DashboardController : Controller
{
    private readonly AppDbContext _dbContext;

    /// <summary>Initializes the dashboard controller.</summary>
    /// <param name="dbContext">The application database context.</param>
    public DashboardController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>Loads the current total for every managed entity type.</summary>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The administrator dashboard.</returns>
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new DashboardVM
        {
            HeroSlideCount = await _dbContext.HeroSlides.CountAsync(cancellationToken),
            ServiceCount = await _dbContext.Services.CountAsync(cancellationToken),
            AboutSectionCount = await _dbContext.AboutSections.CountAsync(cancellationToken),
            AboutFeatureCount = await _dbContext.AboutFeatures.CountAsync(cancellationToken),
            CategoryCount = await _dbContext.Categories.CountAsync(cancellationToken),
            InstructorCount = await _dbContext.Instructors.CountAsync(cancellationToken),
            CourseCount = await _dbContext.Courses.CountAsync(cancellationToken),
            TestimonialCount = await _dbContext.Testimonials.CountAsync(cancellationToken),
            SiteSettingCount = await _dbContext.SiteSettings.CountAsync(cancellationToken),
            FooterLinkCount = await _dbContext.FooterLinks.CountAsync(cancellationToken),
            GalleryImageCount = await _dbContext.GalleryImages.CountAsync(cancellationToken),
            SectionHeadingCount = await _dbContext.SectionHeadings.CountAsync(cancellationToken),
            SubscriberCount = await _dbContext.Subscribers.CountAsync(cancellationToken),
            UserCount = await _dbContext.Users.CountAsync(cancellationToken)
        };

        return View(model);
    }
}
