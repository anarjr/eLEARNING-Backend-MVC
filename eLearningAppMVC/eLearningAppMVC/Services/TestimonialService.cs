using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Testimonial;

namespace eLearningAppMVC.Services;

/// <summary>Implements testimonial persistence and uploaded image lifecycle operations.</summary>
public sealed class TestimonialService : ITestimonialService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;

    /// <summary>Initializes the testimonial service.</summary>
    /// <param name="dbContext">The application database context.</param>
    /// <param name="imageUploadService">The image upload service.</param>
    public TestimonialService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    /// <summary>Gets one page of testimonials.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested testimonial page.</returns>
    public Task<PagedResult<Testimonial>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Testimonials.AsNoTracking()
            .OrderBy(testimonial => testimonial.ClientName)
            .ThenBy(testimonial => testimonial.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    /// <summary>Gets a testimonial by identifier.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The testimonial, or null if it does not exist.</returns>
    public Task<Testimonial?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Testimonials.AsNoTracking()
            .SingleOrDefaultAsync(testimonial => testimonial.Id == id, cancellationToken);
    }

    /// <summary>Creates a testimonial and stores its required image.</summary>
    /// <param name="testimonial">The testimonial data.</param>
    /// <param name="image">The required testimonial image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    public async Task CreateAsync(Testimonial testimonial, IFormFile image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(testimonial);
        ArgumentNullException.ThrowIfNull(image);

        var imageUrl = "/" + await _imageUploadService.SaveAsync(image, cancellationToken);
        var saved = false;
        try
        {
            testimonial.ImageUrl = imageUrl;
            _dbContext.Testimonials.Add(testimonial);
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

    /// <summary>Updates a testimonial and optionally replaces its image.</summary>
    /// <param name="testimonial">The updated testimonial data.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the testimonial was found and updated.</returns>
    public async Task<bool> UpdateAsync(Testimonial testimonial, IFormFile? image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(testimonial);

        var existing = await _dbContext.Testimonials
            .SingleOrDefaultAsync(item => item.Id == testimonial.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        var previousImageUrl = existing.ImageUrl;
        var replacementImageUrl = image is null ? null : "/" + await _imageUploadService.SaveAsync(image, cancellationToken);

        existing.ClientName = testimonial.ClientName;
        existing.Profession = testimonial.Profession;
        existing.Message = testimonial.Message;
        if (replacementImageUrl is not null)
        {
            existing.ImageUrl = replacementImageUrl;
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

    /// <summary>Deletes a testimonial and its uploaded image.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the testimonial was found and deleted.</returns>
    private async Task<bool> DeleteEntityAsync(int id, CancellationToken cancellationToken)
    {
        var testimonial = await _dbContext.Testimonials
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (testimonial is null)
        {
            return false;
        }

        var imageUrl = testimonial.ImageUrl;
        _dbContext.Testimonials.Remove(testimonial);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (IsUploadedImage(imageUrl))
        {
            await _imageUploadService.DeleteAsync(imageUrl, cancellationToken);
        }

        return true;
    }

    public Task<List<TestimonialVM>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.Testimonials.AsNoTracking()
            .OrderBy(testimonial => testimonial.ClientName)
            .ThenBy(testimonial => testimonial.Id)
            .Select(testimonial => new TestimonialVM
            {
                Id = testimonial.Id,
                ClientName = testimonial.ClientName,
                Profession = testimonial.Profession,
                Message = testimonial.Message,
                ImageUrl = testimonial.ImageUrl
            })
            .ToListAsync(cancellationToken);
    }

    public Task<TestimonialDetailVM?> GetDetailAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Testimonials.AsNoTracking()
            .Where(testimonial => testimonial.Id == id)
            .Select(testimonial => new TestimonialDetailVM
            {
                Id = testimonial.Id,
                ClientName = testimonial.ClientName,
                Profession = testimonial.Profession,
                Message = testimonial.Message,
                ImageUrl = testimonial.ImageUrl
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task CreateAsync(TestimonialCreateVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Image is null)
        {
            throw new Exception("Testimonial image is required.");
        }

        await CreateAsync(new Testimonial
        {
            ClientName = request.ClientName,
            Profession = request.Profession,
            Message = request.Message
        }, request.Image, cancellationToken);
    }

    public async Task EditAsync(TestimonialEditVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var updated = await UpdateAsync(new Testimonial
        {
            Id = request.Id,
            ClientName = request.ClientName,
            Profession = request.Profession,
            Message = request.Message
        }, request.Image, cancellationToken);
        if (!updated)
        {
            throw new Exception("Testimonial not found.");
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteEntityAsync(id, cancellationToken))
        {
            throw new Exception("Testimonial not found.");
        }
    }

    private static bool IsUploadedImage(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return false;
        var normalizedPath = imageUrl.Replace('\\', '/').TrimStart('/');
        return normalizedPath.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase)
            || normalizedPath.StartsWith("img/", StringComparison.OrdinalIgnoreCase)
                && Guid.TryParseExact(Path.GetFileNameWithoutExtension(normalizedPath), "N", out _);
    }
}
