using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class YogaResult : BaseEntity
{
    public Guid ChartResultId { get; set; }
    public string YogaName { get; set; } = string.Empty;
    public bool IsPresent { get; set; }
    public string DescriptionKey { get; set; } = string.Empty;

    /// <summary>1 = weak, 2 = moderate, 3 = strong</summary>
    public int Strength { get; set; }

    public ChartResult ChartResult { get; set; } = null!;
}
