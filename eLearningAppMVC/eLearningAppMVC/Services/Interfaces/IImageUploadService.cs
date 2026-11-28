using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines operations for storing and deleting uploaded images.</summary>
public interface IImageUploadService
{
    /// <summary>Validates and stores an image in the web root uploads directory.</summary>
    /// <param name="file">The image file to store.</param>
    /// <param name="cancellationToken">A token that can cancel the file operation.</param>
    /// <returns>The stored image path relative to the web root.</returns>
    Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);

    /// <summary>Deletes an image stored by this service, if it exists.</summary>
    /// <param name="imageUrl">The image path relative to the web root.</param>
    /// <param name="cancellationToken">A token that can cancel the file operation.</param>
    Task DeleteAsync(string? imageUrl, CancellationToken cancellationToken = default);
}
