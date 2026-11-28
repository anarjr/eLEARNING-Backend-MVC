using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Service;

namespace eLearningAppMVC.Services;

/// <summary>Implements persistence operations for home page service cards.</summary>
public sealed class ServiceCardService : IServiceCardService
{
    private readonly AppDbContext _dbContext;

    /// <summary>Initializes the service with the application database context.</summary>
    /// <param name="dbContext">The application database context.</param>
    public ServiceCardService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>Gets one page of services ordered by display order.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The requested page of services.</returns>
    public Task<PagedResult<Models.Service>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Services.AsNoTracking()
            .OrderBy(service => service.Order)
            .ThenBy(service => service.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    /// <summary>Gets a service card by its identifier.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The service card, or null when it does not exist.</returns>
    public Task<Models.Service?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Services.AsNoTracking().SingleOrDefaultAsync(service => service.Id == id, cancellationToken);
    }

    /// <summary>Adds a service card.</summary>
    /// <param name="service">The service card to add.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    public async Task CreateAsync(Models.Service service, CancellationToken cancellationToken = default)
    {
        _dbContext.Services.Add(service);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Updates an existing service card.</summary>
    /// <param name="service">The updated service card values.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>Whether the service card was found and updated.</returns>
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

    /// <summary>Deletes a service card.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>Whether the service card was found and deleted.</returns>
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
