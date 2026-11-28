using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;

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
            .OrderByDescending(subscriber => subscriber.CreateDate)
            .ThenBy(subscriber => subscriber.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<List<Subscriber>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.Subscribers.AsNoTracking()
            .OrderByDescending(subscriber => subscriber.CreateDate)
            .ThenBy(subscriber => subscriber.Id)
            .ToListAsync(cancellationToken);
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

    public async Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteAsync(id, cancellationToken))
        {
            throw new Exception("Subscriber not found.");
        }
    }

    /// <inheritdoc />
    public async Task<bool> SubscribeAsync(string email, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        email = email.Trim();
        if (await _dbContext.Subscribers.AnyAsync(item => item.Email == email, cancellationToken))
        {
            return false;
        }

        var subscriber = new Subscriber { Email = email };
        _dbContext.Subscribers.Add(subscriber);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            _dbContext.Entry(subscriber).State = EntityState.Detached;
            if (await _dbContext.Subscribers.AnyAsync(item => item.Email == email, cancellationToken))
            {
                return false;
            }

            throw;
        }
    }
}
