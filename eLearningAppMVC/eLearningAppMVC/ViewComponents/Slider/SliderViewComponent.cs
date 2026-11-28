using eLearningAppMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.Slider;

public sealed class SliderViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public SliderViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var slides = await _context.HeroSlides
            .AsNoTracking()
            .OrderBy(slide => slide.Order)
            .ThenBy(slide => slide.Id)
            .ToListAsync(HttpContext.RequestAborted);

        return View(slides);
    }
}
