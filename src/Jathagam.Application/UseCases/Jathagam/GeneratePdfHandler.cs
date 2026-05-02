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
        {
            if (reportResponse.Error?.Code == "FORBIDDEN")
                return ApiResponse<byte[]>.Fail("FORBIDDEN", reportResponse.Error.Message);
            return ApiResponse<byte[]>.Fail(
                "NOT_FOUND",
                reportResponse.Error?.Message ?? "Jathagam not found.");
        }

        var report = reportResponse.Data;

        var lang = string.IsNullOrWhiteSpace(language) ? "ta" : language.Trim().ToLowerInvariant();
        if (lang != "en") lang = "ta";

        var predictions = await predictionEngine.GenerateAsync(report.Chart, lang, ct);
        var fullReport = report with { Predictions = predictions };

        var pdfBytes = await pdfService.GenerateJathagamPdfAsync(fullReport, ct);
        return ApiResponse<byte[]>.Ok(pdfBytes);
    }
}
