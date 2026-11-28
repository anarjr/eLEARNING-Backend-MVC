using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.Category;

namespace eLearningAppMVC.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryVM>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(CategoryCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(CategoryEditVM request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
