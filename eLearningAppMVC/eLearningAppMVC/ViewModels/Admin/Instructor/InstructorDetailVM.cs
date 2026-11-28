namespace eLearningAppMVC.ViewModels.Admin.Instructor;

public sealed class InstructorDetailVM
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Designation { get; set; }
    public string ImageUrl { get; set; }
    public string FacebookUrl { get; set; }
    public string TwitterUrl { get; set; }
    public string InstagramUrl { get; set; }
    public int CourseCount { get; set; }
}
