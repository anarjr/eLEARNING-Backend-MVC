using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Course;

namespace eLearningAppMVC.Services;

public sealed class CourseService : ICourseService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;

    public CourseService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    public Task<PagedResult<Course>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Instructor)
            .OrderByDescending(course => course.CreateDate)
            .ThenBy(course => course.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<PagedResult<Course>> GetCatalogPageAsync(int pageNumber, int pageSize, int? categoryId, string? searchTerm, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Instructor)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(course => course.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(course => course.Title.Contains(searchTerm));
        }

        return query.OrderBy(course => course.Title).ThenBy(course => course.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Instructor)
            .SingleOrDefaultAsync(course => course.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories.AsNoTracking()
            .OrderBy(category => category.Order)
            .ThenBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Instructor>> GetInstructorsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Instructors.AsNoTracking()
            .OrderBy(instructor => instructor.FullName)
            .ThenBy(instructor => instructor.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task CreateAsync(Course course, IFormFile image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(course);
        ArgumentNullException.ThrowIfNull(image);

        var imageUrl = await _imageUploadService.SaveAsync(image, cancellationToken);
        var saved = false;
        try
        {
            course.ImageUrl = imageUrl;
            _dbContext.Courses.Add(course);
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

    public async Task<bool> UpdateAsync(Course course, IFormFile? image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(course);

        var existing = await _dbContext.Courses.SingleOrDefaultAsync(item => item.Id == course.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        var previousImageUrl = existing.ImageUrl;
        var replacementImageUrl = image is null ? null : await _imageUploadService.SaveAsync(image, cancellationToken);

        existing.Title = course.Title;
        existing.Price = course.Price;
        existing.Rating = course.Rating;
        existing.ReviewCount = course.ReviewCount;
        existing.DurationHours = course.DurationHours;
        existing.StudentCount = course.StudentCount;
        existing.CategoryId = course.CategoryId;
        existing.InstructorId = course.InstructorId;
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

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _dbContext.Courses.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (course is null)
        {
            return false;
        }

        var imageUrl = course.ImageUrl;
        _dbContext.Courses.Remove(course);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (IsUploadedImage(imageUrl))
        {
            await _imageUploadService.DeleteAsync(imageUrl, cancellationToken);
        }

        return true;
    }

    public Task<List<Course>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Instructor)
            .OrderBy(course => course.Title)
            .ThenBy(course => course.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task CreateAsync(CourseFormVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Image is null)
        {
            throw new Exception("Course image is required.");
        }

        await CreateAsync(new Course
        {
            Title = request.Title,
            Price = request.Price,
            Rating = request.Rating,
            ReviewCount = request.ReviewCount,
            DurationHours = request.DurationHours,
            StudentCount = request.StudentCount,
            CategoryId = request.CategoryId,
            InstructorId = request.InstructorId
        }, request.Image, cancellationToken);
    }

    public async Task EditAsync(CourseFormVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var updated = await UpdateAsync(new Course
        {
            Id = request.Id,
            Title = request.Title,
            Price = request.Price,
            Rating = request.Rating,
            ReviewCount = request.ReviewCount,
            DurationHours = request.DurationHours,
            StudentCount = request.StudentCount,
            CategoryId = request.CategoryId,
            InstructorId = request.InstructorId
        }, request.Image, cancellationToken);
        if (!updated)
        {
            throw new Exception("Course not found.");
        }
    }

    public async Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteAsync(id, cancellationToken))
        {
            throw new Exception("Course not found.");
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
