using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.FooterLink;

namespace eLearningAppMVC.Services.Interfaces;

public interface IFooterLinkService
{
    Task<PagedResult<FooterLink>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<FooterLink?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(FooterLink link, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(FooterLink link, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<FooterLink>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(FooterLinkFormVM request, CancellationToken cancellationToken = default);
    Task EditAsync(FooterLinkFormVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
