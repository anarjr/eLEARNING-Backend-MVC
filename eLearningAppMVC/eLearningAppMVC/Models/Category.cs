namespace eLearningAppMVC.Models;

public class Category : BaseEntity
{
    public string Name { get; set; }

    public string ImageUrl { get; set; }

    public int Order { get; set; }

    public ICollection<Course> Courses { get; set; }
}
