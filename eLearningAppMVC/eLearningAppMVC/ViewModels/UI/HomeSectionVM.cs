namespace eLearningAppMVC.ViewModels.UI;

public sealed class HomeSectionVM<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public string Heading { get; set; } = string.Empty;
    public string SmallHeading { get; set; } = string.Empty;
}
