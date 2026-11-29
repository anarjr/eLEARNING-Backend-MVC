using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Category;

namespace eLearningAppMVC.Services;

public sealed class CategoryService : ICategoryService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;

    public CategoryService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    public Task<PagedResult<Category>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories.AsNoTracking()
            .OrderBy(category => category.Order)
            .ThenBy(category => category.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Categories.AsNoTracking().SingleOrDefaultAsync(category => category.Id == id, cancellationToken);
    }

    public Task<int> GetCourseCountAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Courses.CountAsync(course => course.CategoryId == id, cancellationToken);
    }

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

    private async Task<bool> DeleteEntityAsync(int id, CancellationToken cancellationToken)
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

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteEntityAsync(id, cancellationToken))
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
