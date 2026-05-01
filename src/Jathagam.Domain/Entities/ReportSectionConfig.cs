using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class ReportSectionConfig : BaseEntity
{
    public string SectionKey { get; set; } = string.Empty;
    public bool IsVisible { get; set; } = true;
    public int SortOrder { get; set; } = 0;
    public string LabelKey { get; set; } = string.Empty;
}
