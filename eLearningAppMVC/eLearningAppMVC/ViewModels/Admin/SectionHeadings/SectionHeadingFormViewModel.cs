using System.ComponentModel.DataAnnotations;
using eLearningAppMVC.Helpers.Enums;

namespace eLearningAppMVC.ViewModels.Admin.SectionHeadings;

/// <summary>Contains editable public section heading values.</summary>
public sealed class SectionHeadingFormViewModel
{
    /// <summary>Gets or sets the heading identifier.</summary>
    public int Id { get; set; }
    /// <summary>Gets or sets the section type.</summary>
    [EnumDataType(typeof(SectionType))] public SectionType Section { get; set; }
    /// <summary>Gets or sets the small heading text.</summary>
    [Required, StringLength(150)] public string SmallTitle { get; set; } = string.Empty;
    /// <summary>Gets or sets the main heading text.</summary>
    [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
}
