namespace eLearningAppMVC.Models;

public class Testimonial : BaseEntity
{
    public string ClientName { get; set; }

    public string Profession { get; set; }

    public string Message { get; set; }

    public string ImageUrl { get; set; }
}
