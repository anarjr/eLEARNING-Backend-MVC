using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.Services.Interfaces;

public interface IImageUploadService
{
    Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);

    Task DeleteAsync(string? imageUrl, CancellationToken cancellationToken = default);
}
