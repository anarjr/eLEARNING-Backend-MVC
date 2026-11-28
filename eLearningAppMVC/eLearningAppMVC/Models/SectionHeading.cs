using eLearningAppMVC.Helpers.Enums;

namespace eLearningAppMVC.Models;

public class SectionHeading : BaseEntity
{
    public SectionType Section { get; set; }

    public string SmallTitle { get; set; }

    public string Title { get; set; }
}
