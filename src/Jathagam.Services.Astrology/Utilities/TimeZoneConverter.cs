using NodaTime;

namespace Jathagam.Services.Astrology.Utilities;

/// <summary>
/// Converts local birth date/time + IANA timezone ID to UTC using NodaTime.
/// Handles DST, historical timezone changes, and ambiguous/invalid times.
/// </summary>
internal static class TimeZoneConverter
{
    /// <summary>
    /// Converts a local date+time in the given IANA timezone to UTC.
    /// Uses "lenient" resolution: if the local time is ambiguous (DST fall-back)
    /// the earlier instant is chosen; if it is skipped (DST spring-forward) the
    /// later instant is chosen — both are rare for birth times but safe defaults.
    /// </summary>
    internal static DateTime ToUtc(DateOnly dateOfBirth, TimeOnly timeOfBirth, string ianaTimezoneId)
    {
        var tz = DateTimeZoneProviders.Tzdb[ianaTimezoneId];

        var localDt = new LocalDateTime(
            dateOfBirth.Year, dateOfBirth.Month, dateOfBirth.Day,
            timeOfBirth.Hour, timeOfBirth.Minute, timeOfBirth.Second);

        var zonedDt = tz.AtLeniently(localDt);
        return zonedDt.ToInstant().ToDateTimeUtc();
    }

    /// <summary>
    /// Converts local midnight (00:00:00) of the given date to UTC.
    /// Used for Panchangam sunrise/sunset calculation.
    /// </summary>
    internal static DateTime MidnightToUtc(DateOnly date, string ianaTimezoneId)
    {
        var tz = DateTimeZoneProviders.Tzdb[ianaTimezoneId];
        var localMidnight = new LocalDateTime(date.Year, date.Month, date.Day, 0, 0, 0);
        var zonedMidnight = tz.AtLeniently(localMidnight);
        return zonedMidnight.ToInstant().ToDateTimeUtc();
    }
}
