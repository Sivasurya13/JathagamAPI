using Jathagam.Domain.Common;
using Jathagam.Domain.Enums;

namespace Jathagam.Domain.Entities;

public class ChartResult : BaseEntity
{
    public Guid BirthDetailId { get; set; }

    public Ayanamsa Ayanamsa { get; set; }
    public decimal AyanamsaValue { get; set; }
    public decimal JulianDay { get; set; }

    public decimal LagnaLongitude { get; set; }
    public Rasi LagnaRasi { get; set; }
    public Rasi MoonRasi { get; set; }
    public Rasi SunRasi { get; set; }

    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;

    public BirthDetail BirthDetail { get; set; } = null!;
    public ICollection<PlanetaryPosition> PlanetaryPositions { get; set; } = [];
    public ICollection<HousePosition> HousePositions { get; set; } = [];
    public ICollection<DashaPeriod> DashaPeriods { get; set; } = [];
    public Panchangam? Panchangam { get; set; }
    public ICollection<YogaResult> YogaResults { get; set; } = [];
    public ICollection<DoshaResult> DoshaResults { get; set; } = [];
    public ICollection<SavedJathagam> SavedJathagams { get; set; } = [];
}
