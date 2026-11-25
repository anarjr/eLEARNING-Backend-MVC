using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.Helpers;

/// <summary>Validates that an uploaded file does not exceed a configured size in megabytes.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly long _maximumSizeInBytes;

    /// <summary>Initializes the validator with a maximum file size in megabytes.</summary>
    /// <param name="maximumSizeInMegabytes">The maximum allowed size, in megabytes.</param>
    public MaxFileSizeAttribute(int maximumSizeInMegabytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumSizeInMegabytes);

        _maximumSizeInBytes = (long)maximumSizeInMegabytes * 1024 * 1024;
        ErrorMessage = $"The uploaded file must not exceed {maximumSizeInMegabytes} MB.";
    }

    /// <summary>Validates that the uploaded file is within the configured size limit.</summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="validationContext">The context in which validation is performed.</param>
    /// <returns>A validation result indicating whether the file size is allowed.</returns>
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

        return file.Length <= _maximumSizeInBytes
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage);
    }
}
