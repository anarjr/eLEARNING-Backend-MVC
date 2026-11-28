using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.FooterLink;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines persistence operations for footer links.</summary>
public interface IFooterLinkService
{
    /// <summary>Gets one page of footer links ordered by group and display order.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The requested footer link page.</returns>
    Task<PagedResult<FooterLink>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    /// <summary>Gets a footer link by identifier.</summary>
    /// <param name="id">The link identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The link, or null if it does not exist.</returns>
    Task<FooterLink?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>Creates a footer link.</summary>
    /// <param name="link">The link to add.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task CreateAsync(FooterLink link, CancellationToken cancellationToken = default);
    /// <summary>Updates a footer link.</summary>
    /// <param name="link">The updated link values.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the link was found and updated.</returns>
    Task<bool> UpdateAsync(FooterLink link, CancellationToken cancellationToken = default);
    /// <summary>Deletes a footer link.</summary>
    /// <param name="id">The link identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the link was found and deleted.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<FooterLink>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(FooterLinkFormVM request, CancellationToken cancellationToken = default);
    Task EditAsync(FooterLinkFormVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
