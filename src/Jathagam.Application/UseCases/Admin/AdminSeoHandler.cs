using Jathagam.Application.Common;
using Jathagam.Application.Interfaces;
using Jathagam.Application.Services;
using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Admin;

public record SeoPageDto(Guid Id, string Slug, string TitleKey, string MetaDescriptionKey, string ContentJson, bool IsActive, DateTime UpdatedAt);
public record UpsertSeoPageRequest(string Slug, string TitleKey, string MetaDescriptionKey, string ContentJson, bool IsActive);

public class AdminSeoHandler(IApplicationDbContext db, AuditService audit)
{
    public async Task<ApiResponse<IReadOnlyList<SeoPageDto>>> GetAllAsync(CancellationToken ct)
    {
        var items = await db.SeoPages.OrderBy(s => s.Slug)
            .Select(s => new SeoPageDto(s.Id, s.Slug, s.TitleKey, s.MetaDescriptionKey, s.ContentJson, s.IsActive, s.UpdatedAt))
            .ToListAsync(ct);
        return ApiResponse<IReadOnlyList<SeoPageDto>>.Ok(items);
    }

    public async Task<ApiResponse<SeoPageDto>> UpsertAsync(UpsertSeoPageRequest req, Guid? adminId, CancellationToken ct)
    {
        var existing = await db.SeoPages.FirstOrDefaultAsync(s => s.Slug == req.Slug, ct);
        if (existing is null)
        {
            existing = new SeoPage { Slug = req.Slug };
            db.SeoPages.Add(existing);
        }
        var old = new { existing.TitleKey, existing.MetaDescriptionKey, existing.ContentJson, existing.IsActive };
        existing.TitleKey              = req.TitleKey;
        existing.MetaDescriptionKey    = req.MetaDescriptionKey;
        existing.ContentJson           = req.ContentJson;
        existing.IsActive              = req.IsActive;
        existing.UpdatedAt             = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "UPSERT", "SeoPage", existing.Slug, old, req, ct: ct);
        return ApiResponse<SeoPageDto>.Ok(new SeoPageDto(existing.Id, existing.Slug, existing.TitleKey, existing.MetaDescriptionKey, existing.ContentJson, existing.IsActive, existing.UpdatedAt));
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, Guid? adminId, CancellationToken ct)
    {
        var item = await db.SeoPages.FindAsync([id], ct);
        if (item is null) return ApiResponse<object>.Fail("NOT_FOUND", "SEO page not found.");
        db.SeoPages.Remove(item);
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "DELETE", "SeoPage", id.ToString(), item, ct: ct);
        return ApiResponse<object>.Ok(new { deleted = true });
    }
}
