using eLearningAppMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.Header;

public sealed class HeaderViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public HeaderViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await _context.SiteSettings
            .AsNoTracking()
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync(HttpContext.RequestAborted);

        return View(settings);
    }
}
