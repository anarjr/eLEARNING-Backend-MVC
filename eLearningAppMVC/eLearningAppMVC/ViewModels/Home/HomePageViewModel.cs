using eLearningAppMVC.Models;

namespace eLearningAppMVC.ViewModels.Home;

/// <summary>Contains the CMS-managed content displayed on the public home page.</summary>
public sealed class HomePageViewModel
{
    /// <summary>Gets or sets the ordered hero carousel slides.</summary>
    public IReadOnlyList<HeroSlide> HeroSlides { get; set; } = Array.Empty<HeroSlide>();
    /// <summary>Gets or sets the ordered service cards.</summary>
    public IReadOnlyList<Models.Service> Services { get; set; } = Array.Empty<Models.Service>();
    /// <summary>Gets or sets the about section with its feature list.</summary>
    public AboutSection? AboutSection { get; set; }
    /// <summary>Gets or sets the ordered categories and their course counts.</summary>
    public IReadOnlyList<HomeCategoryViewModel> Categories { get; set; } = Array.Empty<HomeCategoryViewModel>();
    /// <summary>Gets or sets the newest available courses with their related category and instructor.</summary>
    public IReadOnlyList<Course> Courses { get; set; } = Array.Empty<Course>();
    /// <summary>Gets or sets the ordered instructors.</summary>
    public IReadOnlyList<Instructor> Instructors { get; set; } = Array.Empty<Instructor>();
    /// <summary>Gets or sets the available testimonials.</summary>
    public IReadOnlyList<Testimonial> Testimonials { get; set; } = Array.Empty<Testimonial>();
    /// <summary>Gets or sets the headings configured for public sections.</summary>
    public IReadOnlyList<SectionHeading> SectionHeadings { get; set; } = Array.Empty<SectionHeading>();
}
