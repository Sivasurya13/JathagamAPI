using Jathagam.Application.DTOs.Jathagam;

namespace Jathagam.Application.Interfaces;

/// <summary>
/// PDF generation contract. Implemented in Phase 5 using QuestPDF
/// with embedded Tamil Unicode font.
/// </summary>
public interface IPdfService
{
    Task<byte[]> GenerateJathagamPdfAsync(JathagamReportDto report, CancellationToken ct = default);
}
