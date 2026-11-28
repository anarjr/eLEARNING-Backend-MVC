namespace eLearningAppMVC.Models;

public class Course : BaseEntity
{
    public string Title { get; set; }

    public decimal Price { get; set; }

    public int Rating { get; set; }

    public int ReviewCount { get; set; }

    public string ImageUrl { get; set; }

    public decimal DurationHours { get; set; }

    public int StudentCount { get; set; }

    public int CategoryId { get; set; }

    public Category Category { get; set; }

    public int InstructorId { get; set; }

    public Instructor Instructor { get; set; }
}
