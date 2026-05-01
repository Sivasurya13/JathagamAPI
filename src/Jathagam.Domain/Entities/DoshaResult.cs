using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class DoshaResult : BaseEntity
{
    public Guid ChartResultId { get; set; }
    public string DoshaName { get; set; } = string.Empty;
    public bool IsPresent { get; set; }

    /// <summary>0 = none, 1 = mild, 2 = moderate, 3 = severe</summary>
    public int Severity { get; set; }
    public string DescriptionKey { get; set; } = string.Empty;

    public ChartResult ChartResult { get; set; } = null!;
}
