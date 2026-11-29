using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;

namespace eLearningAppMVC.Services.Interfaces;

public interface ISubscriberService
{
    Task<PagedResult<Subscriber>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Subscriber?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> SubscribeAsync(string email, CancellationToken cancellationToken = default);

    Task<List<Subscriber>> GetAllAsync(CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
