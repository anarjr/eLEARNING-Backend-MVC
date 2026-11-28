using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.GalleryImage;

namespace eLearningAppMVC.Services;

/// <summary>Implements gallery image persistence and uploaded file lifecycle operations.</summary>
public sealed class GalleryImageService : IGalleryImageService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;
    /// <summary>Initializes the service with database and file storage dependencies.</summary>
    /// <param name="dbContext">The application database context.</param>
    /// <param name="imageUploadService">The image upload service.</param>
    public GalleryImageService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    /// <summary>Gets one page of gallery images.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The requested gallery image page.</returns>
    public Task<PagedResult<GalleryImage>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default) =>
        _dbContext.GalleryImages.AsNoTracking().OrderBy(image => image.Order).ThenBy(image => image.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);

    /// <summary>Gets a gallery image by identifier.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The image record, or null if it does not exist.</returns>
    public Task<GalleryImage?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dbContext.GalleryImages.AsNoTracking().SingleOrDefaultAsync(image => image.Id == id, cancellationToken);

    /// <summary>Creates a gallery image with its uploaded file.</summary>
    /// <param name="image">The gallery image data.</param>
    /// <param name="file">The required uploaded image file.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    public async Task CreateAsync(GalleryImage image, IFormFile file, CancellationToken cancellationToken = default)
    {
        var imageUrl = await _imageUploadService.SaveAsync(file, cancellationToken);
        var saved = false;
        try
        {
            image.ImageUrl = imageUrl;
            _dbContext.GalleryImages.Add(image);
            await _dbContext.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved) await _imageUploadService.DeleteAsync(imageUrl, CancellationToken.None);
        }
    }

    /// <summary>Updates a gallery image and optionally replaces its file.</summary>
    /// <param name="image">The updated gallery image data.</param>
    /// <param name="file">An optional replacement file.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the image record was found and updated.</returns>
    public async Task<bool> UpdateAsync(GalleryImage image, IFormFile? file, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.GalleryImages.SingleOrDefaultAsync(item => item.Id == image.Id, cancellationToken);
        if (existing is null) return false;
        var oldImageUrl = existing.ImageUrl;
        var newImageUrl = file is null ? null : await _imageUploadService.SaveAsync(file, cancellationToken);
        existing.Order = image.Order;
        if (newImageUrl is not null) existing.ImageUrl = newImageUrl;
        var saved = false;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved && newImageUrl is not null) await _imageUploadService.DeleteAsync(newImageUrl, CancellationToken.None);
        }
        if (newImageUrl is not null && IsUploadedImage(oldImageUrl)) await _imageUploadService.DeleteAsync(oldImageUrl, cancellationToken);
        return true;
    }

    /// <summary>Deletes a gallery image and its uploaded file.</summary>
    /// <param name="id">The image identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the image record was found and deleted.</returns>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.GalleryImages.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (image is null) return false;
        var imageUrl = image.ImageUrl;
        _dbContext.GalleryImages.Remove(image);
        await _dbContext.SaveChangesAsync(cancellationToken);
        if (IsUploadedImage(imageUrl)) await _imageUploadService.DeleteAsync(imageUrl, cancellationToken);
        return true;
    }

    public Task<List<GalleryImage>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.GalleryImages.AsNoTracking()
            .OrderBy(image => image.Order)
            .ThenBy(image => image.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task CreateAsync(GalleryImageCreateVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Image is null)
        {
            throw new Exception("Gallery image is required.");
        }

        await CreateAsync(new GalleryImage { Order = request.Order }, request.Image, cancellationToken);
    }

    public async Task EditAsync(GalleryImageEditVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var updated = await UpdateAsync(new GalleryImage { Id = request.Id, Order = request.Order }, request.Image, cancellationToken);
        if (!updated)
        {
            throw new Exception("Gallery image not found.");
        }
    }

    public async Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteAsync(id, cancellationToken))
        {
            throw new Exception("Gallery image not found.");
        }
    }

    private static bool IsUploadedImage(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return false;
        var normalizedPath = imageUrl.Replace('\\', '/');
        return normalizedPath.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase)
            || normalizedPath.StartsWith("img/", StringComparison.OrdinalIgnoreCase)
                && Guid.TryParseExact(Path.GetFileNameWithoutExtension(normalizedPath), "N", out _);
    }
}
