using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.Course;

namespace eLearningAppMVC.Services.Interfaces;

public interface ICourseService
{
    Task<PagedResult<Course>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<PagedResult<Course>> GetCatalogPageAsync(int pageNumber, int pageSize, int? categoryId, string? searchTerm, CancellationToken cancellationToken = default);

    Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Instructor>> GetInstructorsAsync(CancellationToken cancellationToken = default);

    Task CreateAsync(Course course, IFormFile image, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Course course, IFormFile? image, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<Course>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(CourseFormVM request, CancellationToken cancellationToken = default);
    Task EditAsync(CourseFormVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
