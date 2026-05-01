using Jathagam.Domain.Common;
using Jathagam.Domain.Enums;

namespace Jathagam.Domain.Entities;

public class DashaPeriod : BaseEntity
{
    public Guid ChartResultId { get; set; }

    public Graha Graha { get; set; }

    /// <summary>1 = Maha dasha, 2 = Antara dasha, 3 = Pratyantara dasha</summary>
    public int Level { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    /// <summary>Parent dasha period; null for level 1</summary>
    public Guid? ParentId { get; set; }

    public ChartResult ChartResult { get; set; } = null!;
    public DashaPeriod? Parent { get; set; }
    public ICollection<DashaPeriod> Children { get; set; } = [];
}
