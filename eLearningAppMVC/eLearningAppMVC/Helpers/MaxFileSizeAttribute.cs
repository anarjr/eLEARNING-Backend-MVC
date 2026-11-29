using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace eLearningAppMVC.Helpers;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly long _maximumSizeInBytes;

    public MaxFileSizeAttribute(int maximumSizeInMegabytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumSizeInMegabytes);

        _maximumSizeInBytes = (long)maximumSizeInMegabytes * 1024 * 1024;
        ErrorMessage = $"The uploaded file must not exceed {maximumSizeInMegabytes} MB.";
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

        return file.Length <= _maximumSizeInBytes
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage);
    }
}
