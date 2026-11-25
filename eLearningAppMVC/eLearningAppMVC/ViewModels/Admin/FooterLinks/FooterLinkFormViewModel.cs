using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers.Enums;

namespace eLearningAppMVC.ViewModels.Admin.FooterLinks;

/// <summary>Contains editable footer link values.</summary>
public sealed class FooterLinkFormViewModel
{
    /// <summary>Gets or sets the footer link identifier.</summary>
    public int Id { get; set; }
    /// <summary>Gets or sets the link title.</summary>
    [Required, StringLength(150)] public string Title { get; set; } = string.Empty;
    /// <summary>Gets or sets the destination URL or local path.</summary>
    [Required, StringLength(500)] public string Url { get; set; } = string.Empty;
    /// <summary>Gets or sets the display order.</summary>
    public int Order { get; set; }
    /// <summary>Gets or sets the footer menu group.</summary>
    [EnumDataType(typeof(FooterLinkGroup))] public FooterLinkGroup Group { get; set; }
}
