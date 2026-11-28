using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.SectionHeading;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines persistence operations for public section headings.</summary>
public interface ISectionHeadingService
{
    /// <summary>Gets one page of section headings.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The requested section heading page.</returns>
    Task<PagedResult<SectionHeading>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    /// <summary>Gets a section heading by identifier.</summary>
    /// <param name="id">The heading identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The heading, or null if it does not exist.</returns>
    Task<SectionHeading?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>Creates a section heading.</summary>
    /// <param name="heading">The heading to add.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task CreateAsync(SectionHeading heading, CancellationToken cancellationToken = default);
    /// <summary>Updates a section heading.</summary>
    /// <param name="heading">The updated heading values.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the heading was found and updated.</returns>
    Task<bool> UpdateAsync(SectionHeading heading, CancellationToken cancellationToken = default);
    /// <summary>Deletes a section heading.</summary>
    /// <param name="id">The heading identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the heading was found and deleted.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<SectionHeading>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(SectionHeadingFormVM request, CancellationToken cancellationToken = default);
    Task EditAsync(SectionHeadingFormVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
