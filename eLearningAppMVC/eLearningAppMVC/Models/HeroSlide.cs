namespace eLearningAppMVC.Models;

public class HeroSlide : BaseEntity
{
    public string SubTitle { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public string ImageUrl { get; set; }

    public string PrimaryButtonText { get; set; }

    public string PrimaryButtonLink { get; set; }

    public string SecondaryButtonText { get; set; }

    public string SecondaryButtonLink { get; set; }

    public int Order { get; set; }
}
