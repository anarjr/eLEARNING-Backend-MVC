using eLearningAppMVC.Models;

namespace eLearningAppMVC.ViewModels.UI;

public sealed class HomePageVM
{
    public IReadOnlyList<Models.Service> Services { get; set; } = Array.Empty<Models.Service>();
    public AboutSection? AboutSection { get; set; }
    public IReadOnlyList<HomeCategoryVM> Categories { get; set; } = Array.Empty<HomeCategoryVM>();
    public IReadOnlyList<Course> Courses { get; set; } = Array.Empty<Course>();
    public IReadOnlyList<Instructor> Instructors { get; set; } = Array.Empty<Instructor>();
    public IReadOnlyList<Testimonial> Testimonials { get; set; } = Array.Empty<Testimonial>();
    public IReadOnlyList<SectionHeading> SectionHeadings { get; set; } = Array.Empty<SectionHeading>();
}
