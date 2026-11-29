using System.ComponentModel.DataAnnotations;

namespace eLearningAppMVC.ViewModels.Admin.Service;

public sealed class ServiceFormVM
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Icon { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public int Order { get; set; }
}
