using eLearningAppMVC.Helpers.Enums;

namespace eLearningAppMVC.Models;

public class FooterLink : BaseEntity
{
    public string Title { get; set; }

    public string Url { get; set; }

    public int Order { get; set; }

    public FooterLinkGroup Group { get; set; }
}
