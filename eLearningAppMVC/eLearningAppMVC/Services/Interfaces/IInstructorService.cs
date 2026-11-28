using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.Instructor;

namespace eLearningAppMVC.Services.Interfaces;

public interface IInstructorService
{
    Task<List<InstructorVM>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Instructor?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(InstructorCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(InstructorEditVM request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
