using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.Services;

public sealed class ImageUploadService : IImageUploadService
{
    private readonly IWebHostEnvironment _environment;

    public ImageUploadService(IWebHostEnvironment environment)
    {
        _environment = environment ?? throw new ArgumentNullException(nameof(environment));
    }

    public Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        return file.SaveAsync(_environment, cancellationToken);
    }

    public Task DeleteAsync(string? imageUrl, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        imageUrl.Delete(_environment);
        return Task.CompletedTask;
    }
}
