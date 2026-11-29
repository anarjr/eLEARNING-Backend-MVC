namespace eLearningAppMVC.ViewModels.UI;

public sealed class HomeCategoryVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int CourseCount { get; set; }
}
