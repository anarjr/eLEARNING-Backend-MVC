namespace eLearningAppMVC.Models;

public class AboutSection : BaseEntity
{
    public string SectionTitle { get; set; }

    public string Title { get; set; }

    public string Paragraph1 { get; set; }

    public string Paragraph2 { get; set; }

    public string ImageUrl { get; set; }

    public string ButtonText { get; set; }

    public string ButtonLink { get; set; }

    public ICollection<AboutFeature> Features { get; set; }
}
