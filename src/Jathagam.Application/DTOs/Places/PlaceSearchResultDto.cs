namespace Jathagam.Application.DTOs.Places;

public record PlaceSearchResultDto(
    string Name,
    string DisplayName,
    decimal Latitude,
    decimal Longitude,
    string TimezoneId,
    string CountryCode,
    string State,
    string City
);
