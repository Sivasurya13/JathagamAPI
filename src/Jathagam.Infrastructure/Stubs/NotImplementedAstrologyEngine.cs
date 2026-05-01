using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;

namespace Jathagam.Infrastructure.Stubs;

/// <summary>
/// Temporary stub registered in DI for Phase 2.
/// Replaced by the real SwissEphNet implementation in Phase 3.
/// Always throws to prevent fake data from reaching the client.
/// </summary>
public class NotImplementedAstrologyEngine : IAstrologyEngine
{
    public Task<ChartCalculationResultDto> CalculateAsync(BirthInputDto input, CancellationToken ct = default) =>
        throw new NotImplementedException(
            "The astrology calculation engine is not yet implemented. " +
            "It will be available after Phase 3 is complete.");
}
