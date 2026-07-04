using System.Globalization;
using System.Net.Http.Json;
using System.Web;
using Jathagam.Application.DTOs.Places;
using Jathagam.Infrastructure.Geocoding.Models;
using Microsoft.Extensions.Logging;

namespace Jathagam.Infrastructure.Geocoding;

public class NominatimGeocodingService(
    HttpClient httpClient,
    ILogger<NominatimGeocodingService> logger)
{
    public async Task<IReadOnlyList<PlaceSearchResultDto>> SearchAsync(
        string query, string? languageCode = "en", CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        var encodedQuery = HttpUtility.UrlEncode(query.Trim());
        var lang = languageCode ?? "en";
        var url =
            $"search?q={encodedQuery}&format=json&addressdetails=1&limit=10&accept-language={lang}&countrycodes=in";

        try
        {
            var response = await httpClient.GetFromJsonAsync<List<NominatimResult>>(url, ct);
            if (response is null || response.Count == 0)
                return [];

            return response
                .Where(r =>
                    !string.IsNullOrWhiteSpace(r.DisplayName) &&
                    !string.IsNullOrWhiteSpace(r.Address.CountryCode) &&
                    decimal.TryParse(r.Lat, NumberStyles.Float, CultureInfo.InvariantCulture, out _) &&
                    decimal.TryParse(r.Lon, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                .Select(r =>
                {
                    var city = ResolvePlaceName(
                        r.Name,
                        r.Address.City,
                        r.Address.Town,
                        r.Address.Village,
                        r.Address.County);

                    var countryCode = r.Address.CountryCode.ToUpperInvariant();

                    return new PlaceSearchResultDto(
                        city,
                        r.DisplayName,
                        decimal.Parse(r.Lat, CultureInfo.InvariantCulture),
                        decimal.Parse(r.Lon, CultureInfo.InvariantCulture),
                        ResolveTimezone(countryCode),
                        countryCode,
                        r.Address.State ?? string.Empty,
                        city
                    );
                })
                .ToList()
                .AsReadOnly();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Nominatim geocoding failed for query: {Query}", query);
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

    private static string ResolveTimezone(string countryCode) =>
        countryCode switch
        {
            "IN" => "Asia/Kolkata",
            "LK" => "Asia/Colombo",
            _ => "UTC"
        };
}
