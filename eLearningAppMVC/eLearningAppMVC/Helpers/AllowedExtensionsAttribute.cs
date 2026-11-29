using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.Helpers;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class AllowedExtensionsAttribute : ValidationAttribute
{
    private readonly HashSet<string> _allowedExtensions;

    public AllowedExtensionsAttribute(params string[] extensions)
    {
        ArgumentNullException.ThrowIfNull(extensions);

        if (extensions.Length == 0 || extensions.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("At least one non-empty file extension is required.", nameof(extensions));
        }

        _allowedExtensions = extensions
            .Select(extension => extension.StartsWith('.') ? extension : $".{extension}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        ErrorMessage = "The uploaded file extension is not allowed.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not IFormFile file)
        {
            return new ValidationResult("The value must be an uploaded file.");
        }

        var extension = Path.GetExtension(file.FileName);
        return _allowedExtensions.Contains(extension)
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage);
    }
}
