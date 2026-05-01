using Jathagam.Application.Common;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Jathagam;

public record SaveJathagamRequest(Guid ChartResultId, string Title, Guid? UserId, bool GenerateShareLink);

public class SaveJathagamHandler(IApplicationDbContext db)
{
    public async Task<ApiResponse<SavedJathagamResponseDto>> HandleAsync(SaveJathagamRequest request, CancellationToken ct)
    {
        var chartResult = await db.ChartResults
            .Include(c => c.BirthDetail)
            .FirstOrDefaultAsync(c => c.Id == request.ChartResultId, ct);

        if (chartResult is null)
            return ApiResponse<SavedJathagamResponseDto>.Fail("NOT_FOUND", "Chart result not found.");

        var shareToken = request.GenerateShareLink
            ? Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .Replace("/", "-").Replace("+", "_").Replace("=", "")
            : null;

        var saved = new SavedJathagam
        {
            UserId = request.UserId,
            BirthDetailId = chartResult.BirthDetailId,
            ChartResultId = chartResult.Id,
            Title = string.IsNullOrWhiteSpace(request.Title)
                ? chartResult.BirthDetail.Name
                : request.Title.Trim(),
            ShareToken = shareToken
        };

        db.SavedJathagams.Add(saved);
        await db.SaveChangesAsync(ct);

        return ApiResponse<SavedJathagamResponseDto>.Ok(new SavedJathagamResponseDto(
            saved.Id, saved.Title, saved.ShareToken, saved.CreatedAt));
    }
}

public record SavedJathagamResponseDto(Guid Id, string Title, string? ShareToken, DateTime CreatedAt);
