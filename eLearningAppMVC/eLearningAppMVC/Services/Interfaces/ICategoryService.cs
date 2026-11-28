using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.Category;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines persistence and image operations for course categories.</summary>
public interface ICategoryService
{
    /// <summary>Gets one page of categories in display order.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested category page.</returns>
    Task<PagedResult<Category>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Gets a category by identifier.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The category, or null if it does not exist.</returns>
    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets the number of courses assigned to a category.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The number of assigned courses.</returns>
    Task<int> GetCourseCountAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a category and stores its uploaded image.</summary>
    /// <param name="category">The category data.</param>
    /// <param name="image">The required category image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task CreateAsync(Category category, IFormFile image, CancellationToken cancellationToken = default);

    /// <summary>Updates a category and optionally replaces its image.</summary>
    /// <param name="category">The updated category data.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the category was found and updated.</returns>
    Task<bool> UpdateAsync(Category category, IFormFile? image, CancellationToken cancellationToken = default);

    /// <summary>Deletes a category with no assigned courses and its uploaded image.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the category was deleted; false if missing or still in use.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<CategoryVM>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CategoryDetailVM?> GetDetailAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(CategoryCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(CategoryEditVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
