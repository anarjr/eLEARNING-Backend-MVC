using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.Service;

namespace eLearningAppMVC.Services.Interfaces;

public interface IServiceCardService
{
    Task<PagedResult<Models.Service>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Models.Service?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(Models.Service service, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Models.Service service, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<Models.Service>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(ServiceFormVM request, CancellationToken cancellationToken = default);
    Task EditAsync(ServiceFormVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
