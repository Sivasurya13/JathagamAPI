using Jathagam.Application.DTOs.Jathagam;

namespace Jathagam.Application.Interfaces;

/// <summary>
/// Core astrology calculation engine contract.
/// Implemented in Phase 3 via SwissEphNet.
/// All computation is deterministic given the same input.
/// </summary>
public interface IAstrologyEngine
{
    Task<ChartCalculationResultDto> CalculateAsync(BirthInputDto input, CancellationToken ct = default);
}
