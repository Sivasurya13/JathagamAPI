using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Places;
using Jathagam.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Jathagam.Api.Controllers;

[ApiController]
[Route("api/v1/places")]
public class PlacesController(IGeocodingService geocodingService) : ControllerBase
{
    [HttpGet("search")]
    [EnableRateLimiting("places")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PlaceSearchResultDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search(
        [FromQuery] string q,
        [FromQuery] string lang = "en",
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            return BadRequest(ApiResponse<object>.Fail("INVALID_QUERY", "Search query must be at least 2 characters."));

        var results = await geocodingService.SearchAsync(q, lang, ct);
        return Ok(ApiResponse<IReadOnlyList<PlaceSearchResultDto>>.Ok(results));
    }
}
