using Jathagam.Application.Common;
using Jathagam.Application.Interfaces;
using Jathagam.Application.Services;
using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Admin;

// ── DTOs ──────────────────────────────────────────────────────────────────────

public record TranslationLabelDto(Guid Id, string Key, string Language, string Value, string Context, DateTime UpdatedAt);
public record UpsertTranslationRequest(string Key, string Language, string Value, string Context);

// ── Handler ───────────────────────────────────────────────────────────────────

public class AdminTranslationsHandler(IApplicationDbContext db, AuditService audit)
{
    public async Task<ApiResponse<IReadOnlyList<TranslationLabelDto>>> GetAllAsync(
        string? language, CancellationToken ct)
    {
        var query = db.TranslationLabels.AsQueryable();
        if (!string.IsNullOrWhiteSpace(language))
            query = query.Where(t => t.Language == language);

        var items = await query
            .OrderBy(t => t.Key).ThenBy(t => t.Language)
            .Select(t => new TranslationLabelDto(t.Id, t.Key, t.Language, t.Value, t.Context, t.UpdatedAt))
            .ToListAsync(ct);

        return ApiResponse<IReadOnlyList<TranslationLabelDto>>.Ok(items);
    }

    public async Task<ApiResponse<TranslationLabelDto>> UpsertAsync(
        UpsertTranslationRequest req, Guid? adminId, CancellationToken ct)
    {
        var existing = await db.TranslationLabels
            .FirstOrDefaultAsync(t => t.Key == req.Key && t.Language == req.Language, ct);

        if (existing is null)
        {
            existing = new TranslationLabel { Key = req.Key, Language = req.Language };
            db.TranslationLabels.Add(existing);
        }

        var old = new { existing.Value, existing.Context };
        existing.Value     = req.Value;
        existing.Context   = req.Context;
        existing.UpdatedBy = adminId;
        existing.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "UPSERT", "TranslationLabel", existing.Id.ToString(), old, req, ct: ct);

        return ApiResponse<TranslationLabelDto>.Ok(
            new TranslationLabelDto(existing.Id, existing.Key, existing.Language,
                                    existing.Value, existing.Context, existing.UpdatedAt));
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, Guid? adminId, CancellationToken ct)
    {
        var item = await db.TranslationLabels.FindAsync([id], ct);
        if (item is null)
            return ApiResponse<object>.Fail("NOT_FOUND", "Translation label not found.");

        db.TranslationLabels.Remove(item);
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "DELETE", "TranslationLabel", id.ToString(), item, ct: ct);

        return ApiResponse<object>.Ok(new { deleted = true });
    }
}
