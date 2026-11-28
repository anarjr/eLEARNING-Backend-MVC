using eLearningAppMVC.Data;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.AboutSection;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;

namespace eLearningAppMVC.Services;

/// <summary>Implements editing for the about section and its feature list.</summary>
public sealed class AboutSectionService : IAboutSectionService
{
    private readonly AppDbContext _dbContext;
    private readonly IImageUploadService _imageUploadService;

    /// <summary>Initializes the service with database and image storage dependencies.</summary>
    /// <param name="dbContext">The application database context.</param>
    /// <param name="imageUploadService">The image storage service.</param>
    public AboutSectionService(AppDbContext dbContext, IImageUploadService imageUploadService)
    {
        _dbContext = dbContext;
        _imageUploadService = imageUploadService;
    }

    /// <summary>Gets the single about section and its features.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The about section and its features, or null when it has not been seeded.</returns>
    public Task<AboutSection?> GetAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.AboutSections
            .AsNoTracking()
            .Include(section => section.Features.OrderBy(feature => feature.Order).ThenBy(feature => feature.Id))
            .OrderBy(section => section.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>Updates the about section, its feature items, and an optional image.</summary>
    /// <param name="model">The submitted about section values.</param>
    /// <param name="cancellationToken">A token that can cancel the update.</param>
    /// <returns>Whether the about section and submitted feature identifiers are valid.</returns>
    public async Task<bool> UpdateAsync(AboutEditVM model, CancellationToken cancellationToken = default)
    {
        var section = await _dbContext.AboutSections
            .Include(item => item.Features)
            .SingleOrDefaultAsync(item => item.Id == model.Id, cancellationToken);

        if (section is null)
        {
            return false;
        }

        var existingFeatureIds = section.Features.Select(feature => feature.Id).ToHashSet();
        if (model.Features.Any(feature => feature.Id > 0 && !existingFeatureIds.Contains(feature.Id)))
        {
            return false;
        }

        var previousImageUrl = section.ImageUrl;
        var replacementImageUrl = model.Image is null
            ? null
            : await _imageUploadService.SaveAsync(model.Image, cancellationToken);

        section.SectionTitle = model.SectionTitle;
        section.Title = model.Title;
        section.Paragraph1 = model.Paragraph1;
        section.Paragraph2 = model.Paragraph2;
        section.ButtonText = model.ButtonText;
        section.ButtonLink = model.ButtonLink;
        if (replacementImageUrl is not null)
        {
            section.ImageUrl = replacementImageUrl;
        }

        foreach (var feature in section.Features.ToList())
        {
            var submitted = model.Features.SingleOrDefault(item => item.Id == feature.Id);
            if (submitted is null)
            {
                continue;
            }

            if (submitted.Delete)
            {
                _dbContext.AboutFeatures.Remove(feature);
                continue;
            }

            feature.Text = submitted.Text!.Trim();
            feature.Order = submitted.Order;
        }

        foreach (var feature in model.Features.Where(item => item.Id == 0 && !item.Delete && !string.IsNullOrWhiteSpace(item.Text)))
        {
            section.Features.Add(new AboutFeature
            {
                Text = feature.Text!.Trim(),
                Order = feature.Order
            });
        }

        var saved = false;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved && replacementImageUrl is not null)
            {
                await _imageUploadService.DeleteAsync(replacementImageUrl, CancellationToken.None);
            }
        }

        if (replacementImageUrl is not null && IsUploadedImage(previousImageUrl))
        {
            await _imageUploadService.DeleteAsync(previousImageUrl, cancellationToken);
        }

        return true;
    }

    public async Task EditAsync(AboutEditVM request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!await UpdateAsync(request, cancellationToken))
        {
            throw new Exception("About section not found or contains invalid feature identifiers.");
        }
    }

    private static bool IsUploadedImage(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return false;
        var normalizedPath = imageUrl.Replace('\\', '/');
        return normalizedPath.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase)
            || normalizedPath.StartsWith("img/", StringComparison.OrdinalIgnoreCase)
                && Guid.TryParseExact(Path.GetFileNameWithoutExtension(normalizedPath), "N", out _);
    }
}
