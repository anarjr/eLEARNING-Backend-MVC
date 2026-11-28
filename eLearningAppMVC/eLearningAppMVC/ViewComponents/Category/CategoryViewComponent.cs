using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.ViewModels.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.ViewComponents.Category;

public sealed class CategoryViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public CategoryViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var cancellationToken = HttpContext.RequestAborted;
        var heading = await _context.SectionHeadings.AsNoTracking()
            .Where(item => item.Section == SectionType.Categories)
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        var categories = await _context.Categories.AsNoTracking()
            .OrderBy(category => category.Order)
            .ThenBy(category => category.Id)
            .Select(category => new HomeCategoryVM
            {
                Id = category.Id,
                Name = category.Name,
                ImageUrl = category.ImageUrl,
                CourseCount = category.Courses.Count
            })
            .ToListAsync(cancellationToken);

        return View(new HomeSectionVM<HomeCategoryVM>
        {
            Items = categories,
            Heading = heading?.Title ?? "Popular Categories",
            SmallHeading = heading?.SmallTitle ?? "Categories"
        });
    }
}
