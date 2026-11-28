using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.AboutSection;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines operations for editing the about section and its features.</summary>
public interface IAboutSectionService
{
    /// <summary>Gets the single about section and its features.</summary>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The about section and its features, or null when it has not been seeded.</returns>
    Task<AboutSection?> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Updates the about section, its feature items, and an optional image.</summary>
    /// <param name="model">The submitted about section values.</param>
    /// <param name="cancellationToken">A token that can cancel the update.</param>
    /// <returns>Whether the about section and submitted feature identifiers are valid.</returns>
    Task<bool> UpdateAsync(AboutEditVM model, CancellationToken cancellationToken = default);

    Task EditAsync(AboutEditVM request, CancellationToken cancellationToken = default);
}
