using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Service;

namespace eLearningAppMVC.Services;

public sealed class ServiceCardService : IServiceCardService
{
    private readonly AppDbContext _dbContext;

    public ServiceCardService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<PagedResult<Models.Service>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Services.AsNoTracking()
            .OrderBy(service => service.Order)
            .ThenBy(service => service.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<Models.Service?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Services.AsNoTracking().SingleOrDefaultAsync(service => service.Id == id, cancellationToken);
    }

    public async Task CreateAsync(Models.Service service, CancellationToken cancellationToken = default)
    {
        _dbContext.Services.Add(service);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Models.Service service, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.Services.SingleOrDefaultAsync(item => item.Id == service.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        existing.Icon = service.Icon;
        existing.Title = service.Title;
        existing.Description = service.Description;
        existing.Order = service.Order;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<List<Models.Service>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _dbContext.Services.AsNoTracking().OrderBy(service => service.Order).ThenBy(service => service.Id)
            .ToListAsync(cancellationToken);

    public Task CreateAsync(ServiceFormVM request, CancellationToken cancellationToken = default) =>
        CreateAsync(new Models.Service
        {
            Icon = request.Icon,
            Title = request.Title,
            Description = request.Description,
            Order = request.Order
        }, cancellationToken);

    public async Task EditAsync(ServiceFormVM request, CancellationToken cancellationToken = default)
    {
        var updated = await UpdateAsync(new Models.Service
        {
            Id = request.Id,
            Icon = request.Icon,
            Title = request.Title,
            Description = request.Description,
            Order = request.Order
        }, cancellationToken);
        if (!updated) throw new Exception("Service not found.");
    }

    public async Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteAsync(id, cancellationToken)) throw new Exception("Service not found.");
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var service = await _dbContext.Services.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (service is null)
        {
            return false;
        }

        _dbContext.Services.Remove(service);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
