using Jathagam.Domain.Common;
using Jathagam.Domain.Enums;

namespace Jathagam.Domain.Entities;

public class BirthDetail : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Gender Gender { get; set; }

    public DateOnly DateOfBirth { get; set; }
    public TimeOnly TimeOfBirth { get; set; }
    public bool IsUnknownTime { get; set; } = false;

    public string BirthplaceName { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    /// <summary>IANA timezone identifier e.g. "Asia/Kolkata"</summary>
    public string TimezoneId { get; set; } = string.Empty;

    public string CountryCode { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    public ChartStyle ChartStyle { get; set; } = ChartStyle.South;
    public Language LanguagePreference { get; set; } = Language.Tamil;
    public Ayanamsa Ayanamsa { get; set; } = Ayanamsa.Lahiri;

    public ICollection<SavedJathagam> SavedJathagams { get; set; } = [];
    public ICollection<ChartResult> ChartResults { get; set; } = [];
}
