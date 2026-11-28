using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;
using Microsoft.AspNetCore.Http;
using eLearningAppMVC.ViewModels.Admin.Testimonial;

namespace eLearningAppMVC.Services.Interfaces;

/// <summary>Defines persistence and image operations for student testimonials.</summary>
public interface ITestimonialService
{
    /// <summary>Gets one page of testimonials.</summary>
    /// <param name="pageNumber">The one-based page number.</param>
    /// <param name="pageSize">The maximum number of items on the page.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The requested testimonial page.</returns>
    Task<PagedResult<Testimonial>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Gets a testimonial by identifier.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the database query.</param>
    /// <returns>The testimonial, or null if it does not exist.</returns>
    Task<Testimonial?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates a testimonial and stores its required image.</summary>
    /// <param name="testimonial">The testimonial data.</param>
    /// <param name="image">The required testimonial image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task CreateAsync(Testimonial testimonial, IFormFile image, CancellationToken cancellationToken = default);

    /// <summary>Updates a testimonial and optionally replaces its image.</summary>
    /// <param name="testimonial">The updated testimonial data.</param>
    /// <param name="image">An optional replacement image.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the testimonial was found and updated.</returns>
    Task<bool> UpdateAsync(Testimonial testimonial, IFormFile? image, CancellationToken cancellationToken = default);

    /// <summary>Deletes a testimonial and its uploaded image.</summary>
    /// <param name="id">The testimonial identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>Whether the testimonial was found and deleted.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<TestimonialVM>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TestimonialDetailVM?> GetDetailAsync(int id, CancellationToken cancellationToken = default);
    Task CreateAsync(TestimonialCreateVM request, CancellationToken cancellationToken = default);
    Task EditAsync(TestimonialEditVM request, CancellationToken cancellationToken = default);
    Task DeleteCheckedAsync(int id, CancellationToken cancellationToken = default);
}
