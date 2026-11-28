using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.ViewModels.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.Instructor;

public sealed class InstructorViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public InstructorViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var cancellationToken = HttpContext.RequestAborted;
        var heading = await _context.SectionHeadings.AsNoTracking()
            .Where(item => item.Section == SectionType.Instructors)
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        var instructors = await _context.Instructors.AsNoTracking()
            .OrderBy(instructor => instructor.Id)
            .Take(4)
            .ToListAsync(cancellationToken);

        return View(new HomeSectionVM<Models.Instructor>
        {
            Items = instructors,
            Heading = heading?.Title ?? "Expert Instructors",
            SmallHeading = heading?.SmallTitle ?? "Instructors"
        });
    }
}
