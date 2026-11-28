using eLearningAppMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.About;

public sealed class AboutViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public AboutViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var section = await _context.AboutSections
            .AsNoTracking()
            .Include(item => item.Features.OrderBy(feature => feature.Order).ThenBy(feature => feature.Id))
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync(HttpContext.RequestAborted);

        return View(section);
    }
}
