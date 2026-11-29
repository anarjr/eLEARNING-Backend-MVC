using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.SectionHeading;

namespace eLearningAppMVC.Services;

public sealed class SectionHeadingService : ISectionHeadingService
{
    private readonly AppDbContext _dbContext;
    public SectionHeadingService(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<PagedResult<SectionHeading>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default) =>
        _dbContext.SectionHeadings.AsNoTracking().OrderBy(heading => heading.Section).ThenBy(heading => heading.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);

    public Task<SectionHeading?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dbContext.SectionHeadings.AsNoTracking().SingleOrDefaultAsync(heading => heading.Id == id, cancellationToken);

    public async Task CreateAsync(SectionHeading heading, CancellationToken cancellationToken = default)
    {
        _dbContext.SectionHeadings.Add(heading);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(SectionHeading heading, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.SectionHeadings.SingleOrDefaultAsync(item => item.Id == heading.Id, cancellationToken);
        if (existing is null) return false;
        existing.Section = heading.Section;
        existing.SmallTitle = heading.SmallTitle;
        existing.Title = heading.Title;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<List<SectionHeading>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SectionHeadings.AsNoTracking().OrderBy(heading => heading.Section).ThenBy(heading => heading.Id)
            .ToListAsync(cancellationToken);

    public Task CreateAsync(SectionHeadingFormVM request, CancellationToken cancellationToken = default) =>
        CreateAsync(new SectionHeading { Section = request.Section, SmallTitle = request.SmallTitle, Title = request.Title }, cancellationToken);

    public async Task EditAsync(SectionHeadingFormVM request, CancellationToken cancellationToken = default)
    {
        var updated = await UpdateAsync(new SectionHeading
        {
            Id = request.Id,
            Section = request.Section,
            SmallTitle = request.SmallTitle,
            Title = request.Title
        }, cancellationToken);
        if (!updated) throw new Exception("Section heading not found.");
    }

    public async Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteAsync(id, cancellationToken)) throw new Exception("Section heading not found.");
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var heading = await _dbContext.SectionHeadings.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (heading is null) return false;
        _dbContext.SectionHeadings.Remove(heading);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
