using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.Helpers;

/// <summary>Validates that an uploaded file uses one of the configured filename extensions.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class AllowedExtensionsAttribute : ValidationAttribute
{
    private readonly HashSet<string> _allowedExtensions;

    /// <summary>Initializes the validator with the allowed filename extensions.</summary>
    /// <param name="extensions">Allowed extensions, with or without a leading period.</param>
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

    /// <summary>Validates that the uploaded file has an allowed extension.</summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="validationContext">The context in which validation is performed.</param>
    /// <returns>A validation result indicating whether the extension is allowed.</returns>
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
