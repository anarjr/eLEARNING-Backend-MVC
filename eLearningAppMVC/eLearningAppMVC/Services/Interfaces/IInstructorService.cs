using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.Instructor;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines persistence and image operations for instructors.</summary>
public interface IInstructorService
{
    /// <summary>Gets one page of instructors.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested instructor page.</returns>
    Task<PagedResult<Instructor>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Gets an instructor by identifier.</summary>
    /// <param name="id">The instructor identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The instructor, or null if it does not exist.</returns>
    Task<Instructor?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the number of courses assigned to an instructor.</summary>
    /// <param name="id">The instructor identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The assigned course count.</returns>
    Task<int> GetCourseCountAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates an instructor and stores their required image.</summary>
    /// <param name="instructor">The instructor data.</param>
    /// <param name="image">The required instructor image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task CreateAsync(Instructor instructor, IFormFile image, CancellationToken cancellationToken = default);

    /// <summary>Updates an instructor and optionally replaces their image.</summary>
    /// <param name="instructor">The updated instructor data.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the instructor was found and updated.</returns>
    Task<bool> UpdateAsync(Instructor instructor, IFormFile? image, CancellationToken cancellationToken = default);

    /// <summary>Deletes an instructor with no assigned courses and their uploaded image.</summary>
    /// <param name="id">The instructor identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the instructor was deleted; false if missing or still in use.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<InstructorVM>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<InstructorDetailVM?> GetDetailAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(InstructorCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(InstructorEditVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
