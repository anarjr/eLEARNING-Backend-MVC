using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers.Enums;

namespace eLearningAppMVC.ViewModels.Admin.FooterLink;

public sealed class FooterLinkFormVM
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(500)] public string Url { get; set; } = string.Empty;
    public int Order { get; set; }
    [EnumDataType(typeof(FooterLinkGroup))] public FooterLinkGroup Group { get; set; }
}
