namespace eLearningAppMVC.ViewModels.Admin.Category;

public sealed class CategoryDetailVM
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public int Order { get; set; }
    public int CourseCount { get; set; }
}
