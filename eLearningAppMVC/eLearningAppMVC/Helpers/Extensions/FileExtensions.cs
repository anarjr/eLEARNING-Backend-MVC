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

        var relativePath = fileName.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
        if (Path.IsPathRooted(relativePath))
        {
            throw new ArgumentException("The file path must be relative to the web root.", nameof(fileName));
        }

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
