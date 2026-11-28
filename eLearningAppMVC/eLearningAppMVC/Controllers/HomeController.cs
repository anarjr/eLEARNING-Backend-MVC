using System.Diagnostics;
using eLearningAppMVC.Data;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.Controllers;

public sealed class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new HomePageVM
        {
            Services = await _context.Services.AsNoTracking().OrderBy(service => service.Order).ThenBy(service => service.Id).ToListAsync(cancellationToken),
            AboutSection = await _context.AboutSections.AsNoTracking().Include(section => section.Features)
                .OrderBy(section => section.Id).FirstOrDefaultAsync(cancellationToken),
            Categories = await _context.Categories.AsNoTracking().OrderBy(category => category.Order).ThenBy(category => category.Id)
                .Select(category => new HomeCategoryVM
                {
                    Id = category.Id,
                    Name = category.Name,
                    ImageUrl = category.ImageUrl,
                    CourseCount = category.Courses.Count
                }).ToListAsync(cancellationToken),
            Courses = await _context.Courses.AsNoTracking().Include(course => course.Category).Include(course => course.Instructor)
                .OrderByDescending(course => course.CreateDate).ThenBy(course => course.Id).Take(6).ToListAsync(cancellationToken),
            Instructors = await _context.Instructors.AsNoTracking().OrderBy(instructor => instructor.Id).Take(4).ToListAsync(cancellationToken),
            Testimonials = await _context.Testimonials.AsNoTracking().OrderBy(testimonial => testimonial.Id).ToListAsync(cancellationToken),
            SectionHeadings = await _context.SectionHeadings.AsNoTracking().OrderBy(heading => heading.Section).ThenBy(heading => heading.Id).ToListAsync(cancellationToken)
        };

        return View(model);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
