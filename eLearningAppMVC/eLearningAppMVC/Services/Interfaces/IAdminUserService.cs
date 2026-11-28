using eLearningAppMVC.Helpers;
using eLearningAppMVC.ViewModels.Admin.User;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines administrative read and delete operations for application users.</summary>
public interface IAdminUserService
{
    /// <summary>Gets one page of application users.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of users on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested user page.</returns>
    Task<PagedResult<UserVM>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Gets an application user and assigned roles.</summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The user details, or null if the user does not exist.</returns>
    Task<UserDetailVM?> GetDetailsAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>Deletes an application user unless they are the last administrator.</summary>
    /// <param name="id">The user identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The outcome of the deletion attempt.</returns>
    Task<AdminUserDeleteResult> DeleteAsync(string id, CancellationToken cancellationToken = default);

    Task<List<UserVM>> GetAllAsync(CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(string id, CancellationToken cancellationToken = default);
}
