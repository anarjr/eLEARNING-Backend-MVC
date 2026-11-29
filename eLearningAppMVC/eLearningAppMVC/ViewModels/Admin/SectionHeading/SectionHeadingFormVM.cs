using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers.Enums;

namespace eLearningAppMVC.ViewModels.Admin.SectionHeading;

public sealed class SectionHeadingFormVM
{
    public int Id { get; set; }
    [EnumDataType(typeof(SectionType))] public SectionType Section { get; set; }
    [Required, StringLength(150)] public string SmallTitle { get; set; } = string.Empty;
    [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
}
