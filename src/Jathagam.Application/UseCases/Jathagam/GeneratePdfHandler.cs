using Jathagam.Application.Common;
using Jathagam.Application.Interfaces;

namespace Jathagam.Application.UseCases.Jathagam;

public class GeneratePdfHandler(
    GetJathagamHandler getHandler,
    IPdfService pdfService,
    IPredictionEngine predictionEngine)
{
    public async Task<ApiResponse<byte[]>> HandleAsync(
        Guid chartResultId, Guid? userId, string language, CancellationToken ct)
    {
        var reportResponse = await getHandler.HandleByIdAsync(chartResultId, userId, ct);
        if (!reportResponse.Success || reportResponse.Data is null)
            return ApiResponse<byte[]>.Fail("NOT_FOUND", "Jathagam not found.");

        var report = reportResponse.Data;

        // Regenerate predictions for the requested language if different
        var predictions = await predictionEngine.GenerateAsync(report.Chart, language, ct);
        var fullReport = report with { Predictions = predictions };

        var pdfBytes = await pdfService.GenerateJathagamPdfAsync(fullReport, ct);
        return ApiResponse<byte[]>.Ok(pdfBytes);
    }
}
