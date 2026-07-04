using System.Net.Http.Json;
using System.Web;
using Jathagam.Application.DTOs.Places;
using Jathagam.Infrastructure.Geocoding.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Jathagam.Infrastructure.Geocoding;

public class OpenCageGeocodingService(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<OpenCageGeocodingService> logger)
{
    private readonly string _apiKey = configuration["OpenCage:ApiKey"]
        ?? throw new InvalidOperationException("OpenCage:ApiKey is not configured.");

    public async Task<IReadOnlyList<PlaceSearchResultDto>> SearchAsync(
        string query, string? languageCode = "en", CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        var encodedQuery = HttpUtility.UrlEncode(query.Trim());
        var lang = languageCode ?? "en";
        var url = $"json?q={encodedQuery}&key={_apiKey}&language={lang}&limit=10&no_annotations=0&pretty=0";

        try
        {
            var response = await httpClient.GetFromJsonAsync<OpenCageResponse>(url, ct);

            if (response is null || response.Status.Code != 200)
            {
                logger.LogWarning("OpenCage returned non-200 status: {Code} {Message}",
                    response?.Status.Code, response?.Status.Message);
                return [];
            }

            return response.Results
                .Where(r =>
                    !string.IsNullOrWhiteSpace(r.Formatted) &&
                    !string.IsNullOrWhiteSpace(r.Components.CountryCode))
                .Select(r =>
                {
                    var city = ResolvePlaceName(
                        r.Components.City,
                        r.Components.Town,
                        r.Components.Village,
                        r.Components.County);

                    return new PlaceSearchResultDto(
                        city,
                        r.Formatted,
                        r.Geometry.Lat,
                        r.Geometry.Lng,
                        string.IsNullOrWhiteSpace(r.Annotations.Timezone.Name) ? "UTC" : r.Annotations.Timezone.Name,
                        r.Components.CountryCode.ToUpperInvariant(),
                        r.Components.State ?? string.Empty,
                        city
                    );
                })
                .ToList()
                .AsReadOnly();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "OpenCage geocoding failed for query: {Query}", query);
            return [];
        }
    }

    private static string ResolvePlaceName(params string?[] candidates)
    {
        foreach (var candidate in candidates)
        {
            if (!string.IsNullOrWhiteSpace(candidate))
                return candidate;
        }

        return string.Empty;
    }
}
