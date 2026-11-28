using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.HeroSlide;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines persistence operations for administrator-managed hero slides.</summary>
public interface IHeroSlideService
{
    /// <summary>Gets one page of hero slides ordered for display.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The requested hero slide page.</returns>
    Task<PagedResult<HeroSlide>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Gets a hero slide by its identifier.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The slide, or null when it does not exist.</returns>
    Task<HeroSlide?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a hero slide and stores its uploaded image.</summary>
    /// <param name="slide">The slide data to save.</param>
    /// <param name="image">The required slide image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task CreateAsync(HeroSlide slide, IFormFile image, CancellationToken cancellationToken = default);

    /// <summary>Updates a hero slide and optionally replaces its uploaded image.</summary>
    /// <param name="slide">The slide data to save.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether a slide with that identifier was found and updated.</returns>
    Task<bool> UpdateAsync(HeroSlide slide, IFormFile? image, CancellationToken cancellationToken = default);

    /// <summary>Deletes a hero slide and its owned uploaded image.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether a slide with that identifier was found and deleted.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<HeroSlide>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(HeroSlideCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(HeroSlideEditVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
