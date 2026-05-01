using Jathagam.Domain.Common;
using Jathagam.Domain.Enums;

namespace Jathagam.Domain.Entities;

public class Panchangam : BaseEntity
{
    public Guid ChartResultId { get; set; }

    /// <summary>Tithi number (1–30)</summary>
    public int Tithi { get; set; }
    public string TithiNameKey { get; set; } = string.Empty;

    /// <summary>Yoga number (1–27)</summary>
    public int Yoga { get; set; }
    public string YogaNameKey { get; set; } = string.Empty;

    /// <summary>Karana number (1–11)</summary>
    public int Karana { get; set; }
    public string KaranaNameKey { get; set; } = string.Empty;

    public Nakshatra Nakshatra { get; set; }

    /// <summary>0=Sunday, 1=Monday … 6=Saturday</summary>
    public int Vara { get; set; }
    public string VaraNameKey { get; set; } = string.Empty;

    public DateTime SunriseUtc { get; set; }
    public DateTime SunsetUtc { get; set; }

    public bool IsAmavasai { get; set; }
    public bool IsPournami { get; set; }

    public ChartResult ChartResult { get; set; } = null!;
}
