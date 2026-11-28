using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.Services.Interfaces;

namespace eLearningAppMVC.Services;

/// <summary>Stores image uploads under wwwroot/uploads and limits deletion to that directory.</summary>
public sealed class ImageUploadService : IImageUploadService
{
    private const long MaximumFileSizeInBytes = 2L * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private readonly string _uploadDirectory;

    /// <summary>Initializes the image service using the application's web root.</summary>
    /// <param name="environment">The hosting environment that provides the web root path.</param>
    public ImageUploadService(IWebHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(environment);

        if (string.IsNullOrWhiteSpace(environment.WebRootPath))
        {
            throw new InvalidOperationException("The web root path must be configured before image uploads can be stored.");
        }

        _uploadDirectory = Path.GetFullPath(Path.Combine(environment.WebRootPath, "uploads"));
    }

    /// <summary>Validates and stores an image in the web root uploads directory.</summary>
    /// <param name="file">The image file to store.</param>
    /// <param name="cancellationToken">A token that can cancel the file operation.</param>
    /// <returns>The stored image path relative to the web root.</returns>
    public async Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (file.Length <= 0)
        {
            throw new ArgumentException("The uploaded image must not be empty.", nameof(file));
        }

        if (file.Length > MaximumFileSizeInBytes)
        {
            throw new ArgumentException("The uploaded image must not exceed 2 MB.", nameof(file));
        }

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException("Only .jpg, .jpeg, .png, and .webp image files are allowed.", nameof(file));
        }

        Directory.CreateDirectory(_uploadDirectory);

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var destinationPath = Path.Combine(_uploadDirectory, fileName);

        await using (var destination = new FileStream(
            destinationPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true))
        {
            await file.CopyToAsync(destination, cancellationToken);
        }

        return $"uploads/{fileName}";
    }

    /// <summary>Deletes an image stored by this service, if it exists.</summary>
    /// <param name="imageUrl">The image path relative to the web root.</param>
    /// <param name="cancellationToken">A token that can cancel the file operation.</param>
    public Task DeleteAsync(string? imageUrl, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return Task.CompletedTask;
        }

        var normalizedPath = imageUrl.Replace('\\', '/');
        if (!normalizedPath.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Only images stored in the uploads directory can be deleted.", nameof(imageUrl));
        }

        var relativeFilePath = normalizedPath["uploads/".Length..];
        if (string.IsNullOrWhiteSpace(relativeFilePath) || relativeFilePath.Contains('/'))
        {
            throw new ArgumentException("The image path must refer to a file directly inside the uploads directory.", nameof(imageUrl));
        }

        var filePath = Path.GetFullPath(Path.Combine(_uploadDirectory, relativeFilePath));
        var uploadDirectoryWithSeparator = _uploadDirectory.EndsWith(Path.DirectorySeparatorChar)
            ? _uploadDirectory
            : _uploadDirectory + Path.DirectorySeparatorChar;

        if (!filePath.StartsWith(uploadDirectoryWithSeparator, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The image path is outside the uploads directory.", nameof(imageUrl));
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }
}
