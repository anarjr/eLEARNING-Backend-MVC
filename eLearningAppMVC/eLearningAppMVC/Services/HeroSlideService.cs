using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.HeroSlide;

namespace eLearningAppMVC.Services;

/// <summary>Implements persistence and image management for hero slides.</summary>
public sealed class HeroSlideService : IHeroSlideService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;

    /// <summary>Initializes the service with database and image storage dependencies.</summary>
    /// <param name="dbContext">The application database context.</param>
    /// <param name="imageUploadService">The image storage service.</param>
    public HeroSlideService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    /// <summary>Gets one page of hero slides ordered for display.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The requested hero slide page.</returns>
    public Task<PagedResult<HeroSlide>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.HeroSlides
            .AsNoTracking()
            .OrderBy(slide => slide.Order)
            .ThenBy(slide => slide.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    /// <summary>Gets a hero slide by its identifier.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database operation.</param>
    /// <returns>The slide, or null when it does not exist.</returns>
    public Task<HeroSlide?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.HeroSlides
            .AsNoTracking()
            .SingleOrDefaultAsync(slide => slide.Id == id, cancellationToken);
    }

    /// <summary>Creates a hero slide and stores its uploaded image.</summary>
    /// <param name="slide">The slide data to save.</param>
    /// <param name="image">The required slide image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    public async Task CreateAsync(HeroSlide slide, IFormFile image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(slide);
        ArgumentNullException.ThrowIfNull(image);

        var imageUrl = await _imageUploadService.SaveAsync(image, cancellationToken);
        var saved = false;

        try
        {
            slide.ImageUrl = imageUrl;
            _dbContext.HeroSlides.Add(slide);
            await _dbContext.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved)
            {
                await _imageUploadService.DeleteAsync(imageUrl, CancellationToken.None);
            }
        }
    }

    /// <summary>Updates a hero slide and optionally replaces its uploaded image.</summary>
    /// <param name="slide">The slide data to save.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether a slide with that identifier was found and updated.</returns>
    public async Task<bool> UpdateAsync(HeroSlide slide, IFormFile? image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(slide);

        var existingSlide = await _dbContext.HeroSlides
            .SingleOrDefaultAsync(item => item.Id == slide.Id, cancellationToken);

        if (existingSlide is null)
        {
            return false;
        }

        var previousImageUrl = existingSlide.ImageUrl;
        var replacementImageUrl = image is null
            ? null
            : await _imageUploadService.SaveAsync(image, cancellationToken);

        existingSlide.SubTitle = slide.SubTitle;
        existingSlide.Title = slide.Title;
        existingSlide.Description = slide.Description;
        existingSlide.PrimaryButtonText = slide.PrimaryButtonText;
        existingSlide.PrimaryButtonLink = slide.PrimaryButtonLink;
        existingSlide.SecondaryButtonText = slide.SecondaryButtonText;
        existingSlide.SecondaryButtonLink = slide.SecondaryButtonLink;
        existingSlide.Order = slide.Order;

        if (replacementImageUrl is not null)
        {
            existingSlide.ImageUrl = replacementImageUrl;
        }

        var saved = false;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved && replacementImageUrl is not null)
            {
                await _imageUploadService.DeleteAsync(replacementImageUrl, CancellationToken.None);
            }
        }

        if (replacementImageUrl is not null && IsUploadedImage(previousImageUrl))
        {
            await _imageUploadService.DeleteAsync(previousImageUrl, cancellationToken);
        }

        return true;
    }

    /// <summary>Deletes a hero slide and its owned uploaded image.</summary>
    /// <param name="id">The slide identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether a slide with that identifier was found and deleted.</returns>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var slide = await _dbContext.HeroSlides
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (slide is null)
        {
            return false;
        }

        var imageUrl = slide.ImageUrl;
        _dbContext.HeroSlides.Remove(slide);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (IsUploadedImage(imageUrl))
        {
            await _imageUploadService.DeleteAsync(imageUrl, cancellationToken);
        }

        return true;
    }

    public Task<List<HeroSlide>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.HeroSlides.AsNoTracking()
            .OrderBy(slide => slide.Order)
            .ThenBy(slide => slide.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task CreateAsync(HeroSlideCreateVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Image is null)
        {
            throw new Exception("Hero slide image is required.");
        }

        await CreateAsync(new HeroSlide
        {
            SubTitle = request.SubTitle,
            Title = request.Title,
            Description = request.Description,
            PrimaryButtonText = request.PrimaryButtonText,
            PrimaryButtonLink = request.PrimaryButtonLink,
            SecondaryButtonText = request.SecondaryButtonText,
            SecondaryButtonLink = request.SecondaryButtonLink,
            Order = request.Order
        }, request.Image, cancellationToken);
    }

    public async Task EditAsync(HeroSlideEditVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var updated = await UpdateAsync(new HeroSlide
        {
            Id = request.Id,
            SubTitle = request.SubTitle,
            Title = request.Title,
            Description = request.Description,
            PrimaryButtonText = request.PrimaryButtonText,
            PrimaryButtonLink = request.PrimaryButtonLink,
            SecondaryButtonText = request.SecondaryButtonText,
            SecondaryButtonLink = request.SecondaryButtonLink,
            Order = request.Order
        }, request.Image, cancellationToken);
        if (!updated)
        {
            throw new Exception("Hero slide not found.");
        }
    }

    public async Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteAsync(id, cancellationToken))
        {
            throw new Exception("Hero slide not found.");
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
