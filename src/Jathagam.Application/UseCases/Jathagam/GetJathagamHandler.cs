using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Jathagam;

public class GetJathagamHandler(IApplicationDbContext db)
{
    public async Task<ApiResponse<JathagamReportDto>> HandleByIdAsync(Guid id, Guid? userId, CancellationToken ct)
    {
        var saved = await db.SavedJathagams
            .Include(s => s.BirthDetail)
            .Include(s => s.ChartResult)
            .FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null, ct);

        if (saved is null)
            return ApiResponse<JathagamReportDto>.Fail("NOT_FOUND", "Jathagam not found.");

        // Guests can access their own saves via share token; authenticated users access their own
        if (saved.UserId.HasValue && saved.UserId != userId)
            return ApiResponse<JathagamReportDto>.Fail("FORBIDDEN", "Access denied.");

        return ApiResponse<JathagamReportDto>.Fail("NOT_IMPLEMENTED",
            "Full report reconstruction from DB is implemented in Phase 5.");
    }

    public async Task<ApiResponse<JathagamReportDto>> HandleByShareTokenAsync(string shareToken, CancellationToken ct)
    {
        var saved = await db.SavedJathagams
            .Include(s => s.BirthDetail)
            .Include(s => s.ChartResult)
            .FirstOrDefaultAsync(s => s.ShareToken == shareToken && s.DeletedAt == null, ct);

        if (saved is null)
            return ApiResponse<JathagamReportDto>.Fail("NOT_FOUND", "Shared Jathagam not found.");

        return ApiResponse<JathagamReportDto>.Fail("NOT_IMPLEMENTED",
            "Full report reconstruction from DB is implemented in Phase 5.");
    }
}
