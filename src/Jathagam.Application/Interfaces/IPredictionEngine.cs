using Jathagam.Application.DTOs.Jathagam;

namespace Jathagam.Application.Interfaces;

/// <summary>
/// Rules-based prediction/interpretation engine contract.
/// Implemented in Phase 5. Consumes chart data and returns
/// structured Tamil/English prediction sections.
/// </summary>
public interface IPredictionEngine
{
    Task<PredictionResultDto> GenerateAsync(ChartCalculationResultDto chartData, string language, CancellationToken ct = default);
}
