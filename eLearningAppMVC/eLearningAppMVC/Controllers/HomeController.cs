using System.Diagnostics;
using eLearningAppMVC.Data;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.Controllers;

/// <summary>Displays the public home page and standard site utility pages.</summary>
public sealed class HomeController : Controller
{
    private readonly AppDbContext _dbContext;

    /// <summary>Initializes the home controller.</summary>
    /// <param name="dbContext">The application database context.</param>
    public HomeController(AppDbContext dbContext) => _dbContext = dbContext;

    /// <summary>Loads all managed content needed by the public home page.</summary>
    /// <param name="cancellationToken">A token that can cancel the database queries.</param>
    /// <returns>The database-backed home page.</returns>
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new HomePageViewModel
        {
            HeroSlides = await _dbContext.HeroSlides.AsNoTracking().OrderBy(slide => slide.Order).ThenBy(slide => slide.Id).ToListAsync(cancellationToken),
            Services = await _dbContext.Services.AsNoTracking().OrderBy(service => service.Order).ThenBy(service => service.Id).ToListAsync(cancellationToken),
            AboutSection = await _dbContext.AboutSections.AsNoTracking().Include(section => section.Features)
                .OrderBy(section => section.Id).FirstOrDefaultAsync(cancellationToken),
            Categories = await _dbContext.Categories.AsNoTracking().OrderBy(category => category.Order).ThenBy(category => category.Id)
                .Select(category => new HomeCategoryViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    ImageUrl = category.ImageUrl,
                    CourseCount = category.Courses.Count
                }).ToListAsync(cancellationToken),
            Courses = await _dbContext.Courses.AsNoTracking().Include(course => course.Category).Include(course => course.Instructor)
                .OrderByDescending(course => course.CreateDate).ThenBy(course => course.Id).Take(6).ToListAsync(cancellationToken),
            Instructors = await _dbContext.Instructors.AsNoTracking().OrderBy(instructor => instructor.Id).Take(4).ToListAsync(cancellationToken),
            Testimonials = await _dbContext.Testimonials.AsNoTracking().OrderBy(testimonial => testimonial.Id).ToListAsync(cancellationToken),
            SectionHeadings = await _dbContext.SectionHeadings.AsNoTracking().OrderBy(heading => heading.Section).ThenBy(heading => heading.Id).ToListAsync(cancellationToken)
        };

        return View(model);
    }

    /// <summary>Displays the privacy page.</summary>
    /// <returns>The privacy page.</returns>
    public IActionResult Privacy() => View();

    /// <summary>Displays the standard error page.</summary>
    /// <returns>The error page with the current request identifier.</returns>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
