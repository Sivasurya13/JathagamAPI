using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class TranslationLabel : BaseEntity
{
    /// <summary>Dot-separated key e.g. "report.lagna.title"</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>IETF language tag: "ta" or "en"</summary>
    public string Language { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
    public string Context { get; set; } = string.Empty;

    public Guid? UpdatedBy { get; set; }
}
