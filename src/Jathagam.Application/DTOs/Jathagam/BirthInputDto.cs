using Jathagam.Domain.Enums;

namespace Jathagam.Application.DTOs.Jathagam;

public record BirthInputDto(
    string Name,
    Gender Gender,
    DateOnly DateOfBirth,
    TimeOnly TimeOfBirth,
    bool IsUnknownTime,
    string BirthplaceName,
    decimal Latitude,
    decimal Longitude,
    string TimezoneId,
    string CountryCode,
    string State,
    string City,
    ChartStyle ChartStyle,
    string Language,
    Ayanamsa Ayanamsa
);
