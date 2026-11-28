using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.GalleryImage;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines persistence and image operations for footer gallery images.</summary>
public interface IGalleryImageService
{
    /// <summary>Gets one page of gallery images.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The requested gallery image page.</returns>
    Task<PagedResult<GalleryImage>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    /// <summary>Gets a gallery image by identifier.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The image record, or null if it does not exist.</returns>
    Task<GalleryImage?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    /// <summary>Creates a gallery image with its uploaded file.</summary>
    /// <param name="image">The gallery image data.</param>
    /// <param name="file">The required uploaded image file.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task CreateAsync(GalleryImage image, IFormFile file, CancellationToken cancellationToken = default);
    /// <summary>Updates a gallery image and optionally replaces its file.</summary>
    /// <param name="image">The updated gallery image data.</param>
    /// <param name="file">An optional replacement file.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the image record was found and updated.</returns>
    Task<bool> UpdateAsync(GalleryImage image, IFormFile? file, CancellationToken cancellationToken = default);
    /// <summary>Deletes a gallery image and its uploaded file.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the image record was found and deleted.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<GalleryImage>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(GalleryImageCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(GalleryImageEditVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
