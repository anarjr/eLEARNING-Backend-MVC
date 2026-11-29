using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.SectionHeading;

namespace eLearningAppMVC.Services.Interfaces;

public interface ISectionHeadingService
{
    Task<PagedResult<SectionHeading>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<SectionHeading?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(SectionHeading heading, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(SectionHeading heading, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<SectionHeading>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(SectionHeadingFormVM request, CancellationToken cancellationToken = default);
    Task EditAsync(SectionHeadingFormVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
