using eLearningAppMVC.Helpers;
using eLearningAppMVC.Models;

namespace eLearningAppMVC.ViewModels.UI;

public sealed class CoursesPageVM
{
    public PagedResult<Course> Courses { get; set; } = null!;
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public int? CategoryId { get; set; }
    public string? SearchTerm { get; set; }
}
