using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.HeroSlide;

namespace eLearningAppMVC.Services.Interfaces;

public interface IHeroSlideService
{
    Task<PagedResult<HeroSlide>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<HeroSlide?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(HeroSlide slide, IFormFile image, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(HeroSlide slide, IFormFile? image, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<HeroSlide>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(HeroSlideCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(HeroSlideEditVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
