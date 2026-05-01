using Jathagam.Application.Common;
using Jathagam.Application.Interfaces;
using Jathagam.Application.Services;
using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Admin;

public record RemedyDto(Guid Id, string DoshaName, string RemedyType, string DescriptionKey, bool IsActive, int SortOrder, DateTime UpdatedAt);
public record UpsertRemedyRequest(string DoshaName, string RemedyType, string DescriptionKey, bool IsActive, int SortOrder);

public class AdminRemediesHandler(IApplicationDbContext db, AuditService audit)
{
    public async Task<ApiResponse<IReadOnlyList<RemedyDto>>> GetAllAsync(string? doshaName, CancellationToken ct)
    {
        var query = db.Remedies.AsQueryable();
        if (!string.IsNullOrWhiteSpace(doshaName))
            query = query.Where(r => r.DoshaName == doshaName);
        var items = await query.OrderBy(r => r.SortOrder)
            .Select(r => new RemedyDto(r.Id, r.DoshaName, r.RemedyType, r.DescriptionKey, r.IsActive, r.SortOrder, r.UpdatedAt))
            .ToListAsync(ct);
        return ApiResponse<IReadOnlyList<RemedyDto>>.Ok(items);
    }

    public async Task<ApiResponse<RemedyDto>> CreateAsync(UpsertRemedyRequest req, Guid? adminId, CancellationToken ct)
    {
        var item = new Remedy { DoshaName = req.DoshaName, RemedyType = req.RemedyType, DescriptionKey = req.DescriptionKey, IsActive = req.IsActive, SortOrder = req.SortOrder };
        db.Remedies.Add(item);
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "CREATE", "Remedy", item.Id.ToString(), null, req, ct: ct);
        return ApiResponse<RemedyDto>.Ok(new RemedyDto(item.Id, item.DoshaName, item.RemedyType, item.DescriptionKey, item.IsActive, item.SortOrder, item.UpdatedAt));
    }

    public async Task<ApiResponse<RemedyDto>> UpdateAsync(Guid id, UpsertRemedyRequest req, Guid? adminId, CancellationToken ct)
    {
        var item = await db.Remedies.FindAsync([id], ct);
        if (item is null) return ApiResponse<RemedyDto>.Fail("NOT_FOUND", "Remedy not found.");
        var old = new { item.DoshaName, item.RemedyType, item.DescriptionKey, item.IsActive, item.SortOrder };
        item.DoshaName = req.DoshaName; item.RemedyType = req.RemedyType;
        item.DescriptionKey = req.DescriptionKey; item.IsActive = req.IsActive;
        item.SortOrder = req.SortOrder; item.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "UPDATE", "Remedy", id.ToString(), old, req, ct: ct);
        return ApiResponse<RemedyDto>.Ok(new RemedyDto(item.Id, item.DoshaName, item.RemedyType, item.DescriptionKey, item.IsActive, item.SortOrder, item.UpdatedAt));
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, Guid? adminId, CancellationToken ct)
    {
        var item = await db.Remedies.FindAsync([id], ct);
        if (item is null) return ApiResponse<object>.Fail("NOT_FOUND", "Remedy not found.");
        db.Remedies.Remove(item);
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "DELETE", "Remedy", id.ToString(), item, ct: ct);
        return ApiResponse<object>.Ok(new { deleted = true });
    }
}
