using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace eLearningAppMVC.Services;

/// <summary>Implements administrative newsletter subscriber operations.</summary>
public sealed class SubscriberService : ISubscriberService
{
    private readonly AppDbContext _dbContext;

    /// <summary>Initializes the subscriber service.</summary>
    /// <param name="dbContext">The application database context.</param>
    public SubscriberService(AppDbContext dbContext) => _dbContext = dbContext;

    /// <inheritdoc />
    public Task<PagedResult<Subscriber>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Subscribers.AsNoTracking()
            .OrderByDescending(subscriber => subscriber.SubscribedAt)
            .ThenBy(subscriber => subscriber.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Subscriber?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Subscribers.AsNoTracking()
            .SingleOrDefaultAsync(subscriber => subscriber.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var subscriber = await _dbContext.Subscribers
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (subscriber is null)
        {
            return false;
        }

        _dbContext.Subscribers.Remove(subscriber);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
