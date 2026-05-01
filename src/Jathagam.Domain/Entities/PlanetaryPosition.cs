using Jathagam.Domain.Common;
using Jathagam.Domain.Enums;

namespace Jathagam.Domain.Entities;

public class PlanetaryPosition : BaseEntity
{
    public Guid ChartResultId { get; set; }

    public Graha Graha { get; set; }

    /// <summary>Sidereal longitude in degrees (0–360)</summary>
    public decimal Longitude { get; set; }

    public Rasi Rasi { get; set; }

    /// <summary>Degrees within the rasi (0–30)</summary>
    public decimal DegreeInRasi { get; set; }

    public Nakshatra Nakshatra { get; set; }

    /// <summary>Nakshatra pada (1–4)</summary>
    public int Pada { get; set; }

    /// <summary>Bhava (house) number (1–12)</summary>
    public int House { get; set; }

    public bool IsRetrograde { get; set; }

    /// <summary>Daily motion in degrees; negative for retrograde</summary>
    public decimal SpeedPerDay { get; set; }

    public Rasi NavamsaRasi { get; set; }

    public ChartResult ChartResult { get; set; } = null!;
}
