using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;

namespace Jathagam.Infrastructure.Stubs;

/// <summary>
/// Temporary stub. Replaced by the real rules engine in Phase 5.
/// </summary>
public class NotImplementedPredictionEngine : IPredictionEngine
{
    public Task<PredictionResultDto> GenerateAsync(
        ChartCalculationResultDto chartData, string language, CancellationToken ct = default) =>
        throw new NotImplementedException(
            "The prediction engine is not yet implemented. It will be available after Phase 5.");
}
