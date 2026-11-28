using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.Helpers.Extensions;

public static class FileExtensions
{
    private const long MaximumFileSizeInBytes = 2L * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    public static bool CheckFilesSize(this IFormFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        return file.Length > 0 && file.Length <= MaximumFileSizeInBytes;
    }

    public static bool CheckFileType(this IFormFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        return AllowedExtensions.Contains(Path.GetExtension(file.FileName));
    }

    public static async Task<string> SaveAsync(this IFormFile file, IWebHostEnvironment environment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(environment);

        if (!file.CheckFilesSize())
        {
            throw new ArgumentException("The uploaded image must not exceed 2 MB and must not be empty.", nameof(file));
        }

        if (!file.CheckFileType())
        {
            throw new ArgumentException("Only .jpg, .jpeg, .png, and .webp image files are allowed.", nameof(file));
        }

        if (string.IsNullOrWhiteSpace(environment.WebRootPath))
        {
            throw new InvalidOperationException("The web root path must be configured before image uploads can be stored.");
        }

        var imageDirectory = Path.Combine(environment.WebRootPath, "img");
        Directory.CreateDirectory(imageDirectory);
        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        var destinationPath = Path.Combine(imageDirectory, fileName);

        await using var destination = new FileStream(destinationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await file.CopyToAsync(destination, cancellationToken);
        return $"img/{fileName}";
    }

    public static void Delete(this string fileName, IWebHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(environment);

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(environment.WebRootPath))
        {
            throw new InvalidOperationException("The web root path must be configured before files can be deleted.");
        }

        var normalizedPath = fileName.TrimStart('/', '\\').Replace('\\', '/');
        var isSupportedDirectory = normalizedPath.StartsWith("img/", StringComparison.OrdinalIgnoreCase)
            || normalizedPath.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase);
        var fileNameInDirectory = Path.GetFileName(normalizedPath);
        if (!isSupportedDirectory || string.IsNullOrWhiteSpace(fileNameInDirectory)
            || normalizedPath.EndsWith('/') || normalizedPath.Count(character => character == '/') != 1)
        {
            throw new ArgumentException("The file path must refer to a file directly inside img or uploads.", nameof(fileName));
        }

        var relativePath = normalizedPath.Replace('/', Path.DirectorySeparatorChar);
        var webRootPath = Path.GetFullPath(environment.WebRootPath);
        var filePath = Path.GetFullPath(Path.Combine(webRootPath, relativePath));
        var relativeToRoot = Path.GetRelativePath(webRootPath, filePath);
        if (relativeToRoot == ".." || relativeToRoot.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal) || Path.IsPathRooted(relativeToRoot))
        {
            throw new ArgumentException("The file path must remain inside the web root.", nameof(fileName));
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
