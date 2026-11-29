using eLearningAppMVC.Helpers;
using eLearningAppMVC.ViewModels.Admin.User;

namespace eLearningAppMVC.Services.Interfaces;

public interface IAdminUserService
{
    Task<PagedResult<UserVM>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<UserDetailVM?> GetDetailsAsync(string id, CancellationToken cancellationToken = default);

    Task<AdminUserDeleteResult> DeleteAsync(string id, CancellationToken cancellationToken = default);

    Task<List<UserVM>> GetAllAsync(CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(string id, CancellationToken cancellationToken = default);
}
