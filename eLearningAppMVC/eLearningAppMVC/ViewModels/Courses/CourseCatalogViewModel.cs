using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;

namespace eLearningAppMVC.ViewModels.Courses;

/// <summary>Contains course listings, category filters, and paging state for the public catalog.</summary>
public sealed class CourseCatalogViewModel
{
    /// <summary>Gets or sets the current page of courses.</summary>
    public PagedResult<Course> Courses { get; set; } = null!;
    /// <summary>Gets or sets available category filters.</summary>
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    /// <summary>Gets or sets the selected category filter.</summary>
    public int? CategoryId { get; set; }
    /// <summary>Gets or sets the current search term.</summary>
    public string? SearchTerm { get; set; }
}
