namespace eLearningAppMVC.Models;

public class SiteSetting : BaseEntity
{
    public string SiteName { get; set; }

    public string Address { get; set; }

    public string Phone { get; set; }

    public string Email { get; set; }

    public string TwitterUrl { get; set; }

    public string FacebookUrl { get; set; }

    public string YouTubeUrl { get; set; }

    public string LinkedInUrl { get; set; }

    public string NewsletterText { get; set; }

    public string CopyrightText { get; set; }
}
