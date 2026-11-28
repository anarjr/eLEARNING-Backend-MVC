namespace eLearningAppMVC.Models;

public class AboutFeature : BaseEntity
{
    public string Text { get; set; }

    public int Order { get; set; }

    public int AboutSectionId { get; set; }

    public AboutSection AboutSection { get; set; }
}
