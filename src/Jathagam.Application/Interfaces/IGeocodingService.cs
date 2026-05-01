using Jathagam.Application.DTOs.Places;

namespace Jathagam.Application.Interfaces;

public interface IGeocodingService
{
    Task<IReadOnlyList<PlaceSearchResultDto>> SearchAsync(string query, string? languageCode = "en", CancellationToken ct = default);
}
