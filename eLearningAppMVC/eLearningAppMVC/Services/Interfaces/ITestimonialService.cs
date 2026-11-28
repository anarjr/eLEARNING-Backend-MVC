using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.Testimonial;

namespace eLearningAppMVC.Services.Interfaces;

public interface ITestimonialService
{
    Task<List<TestimonialVM>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Testimonial?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(TestimonialCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(TestimonialEditVM request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
