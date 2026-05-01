using Jathagam.Domain.Enums;

namespace Jathagam.Application.DTOs.Jathagam;

public record JathagamReportDto(
    Guid Id,
    BirthSummaryDto BirthDetails,
    ChartCalculationResultDto Chart,
    PredictionResultDto Predictions,
    DateTime GeneratedAt
);

public record BirthSummaryDto(
    string Name,
    string Gender,
    DateOnly DateOfBirth,
    TimeOnly TimeOfBirth,
    bool IsUnknownTime,
    string BirthplaceName,
    string TimezoneId
);

public record PredictionResultDto(
    string? Personality,
    string? Family,
    string? Marriage,
    string? Career,
    string? Education,
    string? Wealth,
    string? Health,
    string? Spirituality,
    IReadOnlyList<string> Remedies
);
