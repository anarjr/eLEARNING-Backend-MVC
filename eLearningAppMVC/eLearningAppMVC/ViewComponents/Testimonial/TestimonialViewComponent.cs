using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.ViewModels.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.Testimonial;

public sealed class TestimonialViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public TestimonialViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var cancellationToken = HttpContext.RequestAborted;
        var heading = await _context.SectionHeadings.AsNoTracking()
            .Where(item => item.Section == SectionType.Testimonials)
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        var testimonials = await _context.Testimonials.AsNoTracking()
            .OrderBy(testimonial => testimonial.Id)
            .ToListAsync(cancellationToken);

        return View(new HomeSectionVM<Models.Testimonial>
        {
            Items = testimonials,
            Heading = heading?.Title ?? "Our Students Say!",
            SmallHeading = heading?.SmallTitle ?? "Testimonial"
        });
    }
}
