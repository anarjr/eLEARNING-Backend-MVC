namespace eLearningAppMVC.Models;

public class Instructor : BaseEntity
{
    public string FullName { get; set; }

    public string Designation { get; set; }

    public string ImageUrl { get; set; }

    public string FacebookUrl { get; set; }

    public string TwitterUrl { get; set; }

    public string InstagramUrl { get; set; }

    public ICollection<Course> Courses { get; set; }
}
