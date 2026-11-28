using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.ViewModels.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.Course;

public sealed class CourseViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public CourseViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var cancellationToken = HttpContext.RequestAborted;
        var heading = await _context.SectionHeadings.AsNoTracking()
            .Where(item => item.Section == SectionType.Courses)
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        var courses = await _context.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Instructor)
            .OrderByDescending(course => course.CreateDate)
            .ThenBy(course => course.Id)
            .Take(6)
            .ToListAsync(cancellationToken);

        return View(new HomeSectionVM<Models.Course>
        {
            Items = courses,
            Heading = heading?.Title ?? "Popular Courses",
            SmallHeading = heading?.SmallTitle ?? "Courses"
        });
    }
}
