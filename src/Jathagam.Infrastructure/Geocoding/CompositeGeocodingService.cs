using Jathagam.Application.DTOs.Places;
using Jathagam.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Jathagam.Infrastructure.Geocoding;

public class CompositeGeocodingService(
    OpenCageGeocodingService openCageGeocodingService,
    NominatimGeocodingService nominatimGeocodingService,
    ILogger<CompositeGeocodingService> logger) : IGeocodingService
{
    public async Task<IReadOnlyList<PlaceSearchResultDto>> SearchAsync(
        string query, string? languageCode = "en", CancellationToken ct = default)
    {
        var openCageResults = await openCageGeocodingService.SearchAsync(query, languageCode, ct);
        if (openCageResults.Count > 0)
            return openCageResults;

        logger.LogInformation(
            "OpenCage returned no results for query {Query}; falling back to Nominatim.",
            query);

        return await nominatimGeocodingService.SearchAsync(query, languageCode, ct);
    }
}
