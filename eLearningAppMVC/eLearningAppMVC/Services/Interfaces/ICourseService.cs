using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.Course;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines course persistence, related lookup, and image operations.</summary>
public interface ICourseService
{
    /// <summary>Gets one page of courses with their category and instructor.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested course page.</returns>
    Task<PagedResult<Course>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Gets one page from the public course catalog with optional category and title filters.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="categoryId">An optional category filter.</param>
    /// <param name="searchTerm">An optional course title search term.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The filtered course page.</returns>
    Task<PagedResult<Course>> GetCatalogPageAsync(int pageNumber, int pageSize, int? categoryId, string? searchTerm, CancellationToken cancellationToken = default);

    /// <summary>Gets a course with its category and instructor.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The course, or null if it does not exist.</returns>
    Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets categories available for assigning to a course.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The available categories.</returns>
    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets instructors available for assigning to a course.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The available instructors.</returns>
    Task<IReadOnlyList<Instructor>> GetInstructorsAsync(CancellationToken cancellationToken = default);

    /// <summary>Creates a course and stores its required image.</summary>
    /// <param name="course">The course data.</param>
    /// <param name="image">The required course image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task CreateAsync(Course course, IFormFile image, CancellationToken cancellationToken = default);

    /// <summary>Updates a course and optionally replaces its image.</summary>
    /// <param name="course">The updated course data.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the course was found and updated.</returns>
    Task<bool> UpdateAsync(Course course, IFormFile? image, CancellationToken cancellationToken = default);

    /// <summary>Deletes a course and its uploaded image.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the course was found and deleted.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<Course>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(CourseFormVM request, CancellationToken cancellationToken = default);
    Task EditAsync(CourseFormVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
