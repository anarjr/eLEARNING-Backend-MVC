using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.FooterLink;

namespace eLearningAppMVC.Services;

public sealed class FooterLinkService : IFooterLinkService
{
    private readonly AppDbContext _dbContext;
    public FooterLinkService(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<PagedResult<FooterLink>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default) =>
        _dbContext.FooterLinks.AsNoTracking().OrderBy(link => link.Group).ThenBy(link => link.Order).ThenBy(link => link.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);

    public Task<FooterLink?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dbContext.FooterLinks.AsNoTracking().SingleOrDefaultAsync(link => link.Id == id, cancellationToken);

    public async Task CreateAsync(FooterLink link, CancellationToken cancellationToken = default)
    {
        _dbContext.FooterLinks.Add(link);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(FooterLink link, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.FooterLinks.SingleOrDefaultAsync(item => item.Id == link.Id, cancellationToken);
        if (existing is null) return false;
        existing.Title = link.Title;
        existing.Url = link.Url;
        existing.Order = link.Order;
        existing.Group = link.Group;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<List<FooterLink>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _dbContext.FooterLinks.AsNoTracking().OrderBy(link => link.Group).ThenBy(link => link.Order).ThenBy(link => link.Id)
            .ToListAsync(cancellationToken);

    public Task CreateAsync(FooterLinkFormVM request, CancellationToken cancellationToken = default) =>
        CreateAsync(new FooterLink
        {
            Title = request.Title,
            Url = request.Url,
            Order = request.Order,
            Group = request.Group
        }, cancellationToken);

    public async Task EditAsync(FooterLinkFormVM request, CancellationToken cancellationToken = default)
    {
        var updated = await UpdateAsync(new FooterLink
        {
            Id = request.Id,
            Title = request.Title,
            Url = request.Url,
            Order = request.Order,
            Group = request.Group
        }, cancellationToken);
        if (!updated) throw new Exception("Footer link not found.");
    }

    public async Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteAsync(id, cancellationToken)) throw new Exception("Footer link not found.");
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var link = await _dbContext.FooterLinks.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (link is null) return false;
        _dbContext.FooterLinks.Remove(link);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
