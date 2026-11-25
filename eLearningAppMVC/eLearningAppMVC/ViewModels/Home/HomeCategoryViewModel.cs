namespace eLearningAppMVC.ViewModels.Home;

/// <summary>Contains category card data and its course count for the home page.</summary>
public sealed class HomeCategoryViewModel
{
    /// <summary>Gets or sets the category identifier.</summary>
    public int Id { get; set; }
    /// <summary>Gets or sets the category name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Gets or sets the category image path.</summary>
    public string ImageUrl { get; set; } = string.Empty;
    /// <summary>Gets or sets the number of courses assigned to this category.</summary>
    public int CourseCount { get; set; }
}
