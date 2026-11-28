using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Course;

namespace eLearningAppMVC.Services;

/// <summary>Implements course persistence and uploaded image lifecycle operations.</summary>
public sealed class CourseService : ICourseService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;

    /// <summary>Initializes the course service.</summary>
    /// <param name="dbContext">The application database context.</param>
    /// <param name="imageUploadService">The image upload service.</param>
    public CourseService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    /// <summary>Gets one page of courses with their category and instructor.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested course page.</returns>
    public Task<PagedResult<Course>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Instructor)
            .OrderByDescending(course => course.CreateDate)
            .ThenBy(course => course.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    /// <summary>Gets one page from the public course catalog with optional category and title filters.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="categoryId">An optional category filter.</param>
    /// <param name="searchTerm">An optional course title search term.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The filtered course page.</returns>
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

    /// <summary>Gets a course with its category and instructor.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The course, or null if it does not exist.</returns>
    public Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Instructor)
            .SingleOrDefaultAsync(course => course.Id == id, cancellationToken);
    }

    /// <summary>Gets categories available for assigning to a course.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The available categories.</returns>
    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories.AsNoTracking()
            .OrderBy(category => category.Order)
            .ThenBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    /// <summary>Gets instructors available for assigning to a course.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The available instructors.</returns>
    public async Task<IReadOnlyList<Instructor>> GetInstructorsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Instructors.AsNoTracking()
            .OrderBy(instructor => instructor.FullName)
            .ThenBy(instructor => instructor.Id)
            .ToListAsync(cancellationToken);
    }

    /// <summary>Creates a course and stores its required image.</summary>
    /// <param name="course">The course data.</param>
    /// <param name="image">The required course image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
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

    /// <summary>Updates a course and optionally replaces its image.</summary>
    /// <param name="course">The updated course data.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the course was found and updated.</returns>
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

    /// <summary>Deletes a course and its uploaded image.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the course was found and deleted.</returns>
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
