using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines administrative operations for newsletter subscribers.</summary>
public interface ISubscriberService
{
    /// <summary>Gets one page of subscribers.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested subscriber page.</returns>
    Task<PagedResult<Subscriber>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Gets a subscriber by identifier.</summary>
    /// <param name="id">The subscriber identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The subscriber, or null if it does not exist.</returns>
    Task<Subscriber?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Deletes a subscriber.</summary>
    /// <param name="id">The subscriber identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>Whether the subscriber was found and deleted.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Adds a newsletter subscriber unless the email is already subscribed.</summary>
    /// <param name="email">The validated subscriber email address.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>True when a new subscription was created; otherwise, false for a duplicate.</returns>
    Task<bool> SubscribeAsync(string email, CancellationToken cancellationToken = default);

    Task<List<Subscriber>> GetAllAsync(CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
