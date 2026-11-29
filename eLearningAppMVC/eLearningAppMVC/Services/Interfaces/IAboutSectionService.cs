using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.AboutSection;

namespace eLearningAppMVC.Services.Interfaces;

public interface IAboutSectionService
{
    Task<AboutSection?> GetAsync(CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(AboutEditVM model, CancellationToken cancellationToken = default);

    Task EditAsync(AboutEditVM request, CancellationToken cancellationToken = default);
}
