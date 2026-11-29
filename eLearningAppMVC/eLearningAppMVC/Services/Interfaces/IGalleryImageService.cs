using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.GalleryImage;

namespace eLearningAppMVC.Services.Interfaces;

public interface IGalleryImageService
{
    Task<PagedResult<GalleryImage>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<GalleryImage?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(GalleryImage image, IFormFile file, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(GalleryImage image, IFormFile? file, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<GalleryImage>> GetAllAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(GalleryImageCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(GalleryImageEditVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
