using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Category;

namespace eLearningAppMVC.Services;

/// <summary>Implements category persistence and uploaded image lifecycle operations.</summary>
public sealed class CategoryService : ICategoryService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;

    /// <summary>Initializes the category service.</summary>
    /// <param name="dbContext">The application database context.</param>
    /// <param name="imageUploadService">The image upload service.</param>
    public CategoryService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    /// <summary>Gets one page of categories in display order.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested category page.</returns>
    public Task<PagedResult<Category>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories.AsNoTracking()
            .OrderBy(category => category.Order)
            .ThenBy(category => category.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    /// <summary>Gets a category by identifier.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The category, or null if it does not exist.</returns>
    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories.AsNoTracking().SingleOrDefaultAsync(category => category.Id == id, cancellationToken);
    }

    /// <summary>Gets the number of courses assigned to a category.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The number of assigned courses.</returns>
    public Task<int> GetCourseCountAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Courses.CountAsync(course => course.CategoryId == id, cancellationToken);
    }

    /// <summary>Creates a category and stores its uploaded image.</summary>
    /// <param name="category">The category data.</param>
    /// <param name="image">The required category image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    public async Task CreateAsync(Category category, IFormFile image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(category);
        ArgumentNullException.ThrowIfNull(image);

        var imageUrl = await _imageUploadService.SaveAsync(image, cancellationToken);
        var saved = false;
        try
        {
            category.ImageUrl = imageUrl;
            _dbContext.Categories.Add(category);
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

    /// <summary>Updates a category and optionally replaces its image.</summary>
    /// <param name="category">The updated category data.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the category was found and updated.</returns>
    public async Task<bool> UpdateAsync(Category category, IFormFile? image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(category);

        var existing = await _dbContext.Categories.SingleOrDefaultAsync(item => item.Id == category.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        var previousImageUrl = existing.ImageUrl;
        var replacementImageUrl = image is null ? null : await _imageUploadService.SaveAsync(image, cancellationToken);

        existing.Name = category.Name;
        existing.Order = category.Order;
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

    /// <summary>Deletes a category with no assigned courses and its uploaded image.</summary>
    /// <param name="id">The category identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the category was deleted; false if missing or still in use.</returns>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (category is null || await _dbContext.Courses.AnyAsync(course => course.CategoryId == id, cancellationToken))
        {
            return false;
        }

        var imageUrl = category.ImageUrl;
        _dbContext.Categories.Remove(category);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (IsUploadedImage(imageUrl))
        {
            await _imageUploadService.DeleteAsync(imageUrl, cancellationToken);
        }

        return true;
    }

    public Task<List<CategoryVM>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories.AsNoTracking()
            .OrderBy(category => category.Order)
            .ThenBy(category => category.Id)
            .Select(category => new CategoryVM
            {
                Id = category.Id,
                Name = category.Name,
                ImageUrl = category.ImageUrl,
                Order = category.Order,
                CourseCount = category.Courses.Count
            })
            .ToListAsync(cancellationToken);
    }

    public Task<CategoryDetailVM?> GetDetailAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories.AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new CategoryDetailVM
            {
                Id = category.Id,
                Name = category.Name,
                ImageUrl = category.ImageUrl,
                Order = category.Order,
                CourseCount = category.Courses.Count
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task CreateAsync(CategoryCreateVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Image is null)
        {
            throw new Exception("Category image is required.");
        }

        await CreateAsync(new Category { Name = request.Name, Order = request.Order }, request.Image, cancellationToken);
    }

    public async Task EditAsync(CategoryEditVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var updated = await UpdateAsync(new Category { Id = request.Id, Name = request.Name, Order = request.Order }, request.Image, cancellationToken);
        if (!updated)
        {
            throw new Exception("Category not found.");
        }
    }

    public async Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteAsync(id, cancellationToken))
        {
            throw new Exception("Category not found or is in use.");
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
