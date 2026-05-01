using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class SeoPage : BaseEntity
{
    public string Slug { get; set; } = string.Empty;
    public string TitleKey { get; set; } = string.Empty;
    public string MetaDescriptionKey { get; set; } = string.Empty;

    /// <summary>JSON content blocks for the page body</summary>
    public string ContentJson { get; set; } = "{}";

    public bool IsActive { get; set; } = true;
}
