using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;
using eLearningAppMVC.ViewModels.Admin.Instructor;

namespace eLearningAppMVC.Services;

public sealed class InstructorService : IInstructorService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;

    public InstructorService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    public Task<PagedResult<Instructor>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _dbContext.Instructors.AsNoTracking()
            .OrderBy(instructor => instructor.FullName)
            .ThenBy(instructor => instructor.Id)
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<Instructor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Instructors.AsNoTracking().SingleOrDefaultAsync(instructor => instructor.Id == id, cancellationToken);
    }

    public Task<int> GetCourseCountAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Courses.CountAsync(course => course.InstructorId == id, cancellationToken);
    }

    public async Task CreateAsync(Instructor instructor, IFormFile image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(instructor);
        ArgumentNullException.ThrowIfNull(image);

        var imageUrl = "/" + await _imageUploadService.SaveAsync(image, cancellationToken);
        var saved = false;
        try
        {
            instructor.ImageUrl = imageUrl;
            _dbContext.Instructors.Add(instructor);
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

    public async Task<bool> UpdateAsync(Instructor instructor, IFormFile? image, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(instructor);

        var existing = await _dbContext.Instructors.SingleOrDefaultAsync(item => item.Id == instructor.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        var previousImageUrl = existing.ImageUrl;
        var replacementImageUrl = image is null ? null : "/" + await _imageUploadService.SaveAsync(image, cancellationToken);

        existing.FullName = instructor.FullName;
        existing.Designation = instructor.Designation;
        existing.FacebookUrl = instructor.FacebookUrl;
        existing.TwitterUrl = instructor.TwitterUrl;
        existing.InstagramUrl = instructor.InstagramUrl;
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
        var instructor = await _dbContext.Instructors.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (instructor is null || await _dbContext.Courses.AnyAsync(course => course.InstructorId == id, cancellationToken))
        {
            return false;
        }

        var imageUrl = instructor.ImageUrl;
        _dbContext.Instructors.Remove(instructor);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (IsUploadedImage(imageUrl))
        {
            await _imageUploadService.DeleteAsync(imageUrl, cancellationToken);
        }

        return true;
    }

    public Task<List<InstructorVM>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.Instructors.AsNoTracking()
            .OrderBy(instructor => instructor.FullName)
            .ThenBy(instructor => instructor.Id)
            .Select(instructor => new InstructorVM
            {
                Id = instructor.Id,
                FullName = instructor.FullName,
                Designation = instructor.Designation,
                ImageUrl = instructor.ImageUrl,
                FacebookUrl = instructor.FacebookUrl,
                TwitterUrl = instructor.TwitterUrl,
                InstagramUrl = instructor.InstagramUrl,
                CourseCount = instructor.Courses.Count
            })
            .ToListAsync(cancellationToken);
    }

    public Task<InstructorDetailVM?> GetDetailAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Instructors.AsNoTracking()
            .Where(instructor => instructor.Id == id)
            .Select(instructor => new InstructorDetailVM
            {
                Id = instructor.Id,
                FullName = instructor.FullName,
                Designation = instructor.Designation,
                ImageUrl = instructor.ImageUrl,
                FacebookUrl = instructor.FacebookUrl,
                TwitterUrl = instructor.TwitterUrl,
                InstagramUrl = instructor.InstagramUrl,
                CourseCount = instructor.Courses.Count
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task CreateAsync(InstructorCreateVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Image is null)
        {
            throw new Exception("Instructor image is required.");
        }

        await CreateAsync(new Instructor
        {
            FullName = request.FullName,
            Designation = request.Designation,
            FacebookUrl = request.FacebookUrl,
            TwitterUrl = request.TwitterUrl,
            InstagramUrl = request.InstagramUrl
        }, request.Image, cancellationToken);
    }

    public async Task EditAsync(InstructorEditVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var updated = await UpdateAsync(new Instructor
        {
            Id = request.Id,
            FullName = request.FullName,
            Designation = request.Designation,
            FacebookUrl = request.FacebookUrl,
            TwitterUrl = request.TwitterUrl,
            InstagramUrl = request.InstagramUrl
        }, request.Image, cancellationToken);
        if (!updated)
        {
            throw new Exception("Instructor not found.");
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!await DeleteEntityAsync(id, cancellationToken))
        {
            throw new Exception("Instructor not found or is in use.");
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
