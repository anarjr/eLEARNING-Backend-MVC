using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.Service;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines persistence operations for home page service cards.</summary>
public interface IServiceCardService
{
    /// <summary>Gets one page of services ordered by display order.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The requested page of services.</returns>
    Task<PagedResult<Models.Service>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Gets a service card by its identifier.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The service card, or null when it does not exist.</returns>
    Task<Models.Service?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Adds a service card.</summary>
    /// <param name="service">The service card to add.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    Task CreateAsync(Models.Service service, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing service card.</summary>
    /// <param name="service">The updated service card values.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>Whether the service card was found and updated.</returns>
    Task<bool> UpdateAsync(Models.Service service, CancellationToken cancellationToken = default);

    /// <summary>Deletes a service card.</summary>
    /// <param name="id">The service identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>Whether the service card was found and deleted.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<Models.Service>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(ServiceFormVM request, CancellationToken cancellationToken = default);
    Task EditAsync(ServiceFormVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
