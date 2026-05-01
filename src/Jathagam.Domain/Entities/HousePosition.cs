using Jathagam.Domain.Common;
using Jathagam.Domain.Enums;

namespace Jathagam.Domain.Entities;

public class HousePosition : BaseEntity
{
    public Guid ChartResultId { get; set; }

    /// <summary>Bhava number (1–12)</summary>
    public int HouseNumber { get; set; }

    public Rasi Rasi { get; set; }

    /// <summary>Cusp longitude in degrees (0–360 sidereal)</summary>
    public decimal CuspLongitude { get; set; }

    public ChartResult ChartResult { get; set; } = null!;
}
