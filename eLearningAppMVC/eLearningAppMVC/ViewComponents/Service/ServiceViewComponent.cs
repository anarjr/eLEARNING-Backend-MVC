using eLearningAppMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.Service;

public sealed class ServiceViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public ServiceViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var services = await _context.Services
            .AsNoTracking()
            .OrderBy(service => service.Order)
            .ThenBy(service => service.Id)
            .ToListAsync(HttpContext.RequestAborted);

        return View(services);
    }
}
