using Jathagam.Application.Common;
using Jathagam.Application.Interfaces;
using Jathagam.Application.Services;
using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Admin;

public record FaqItemDto(Guid Id, string QuestionKey, string AnswerKey, int SortOrder, bool IsActive, DateTime UpdatedAt);
public record UpsertFaqRequest(string QuestionKey, string AnswerKey, int SortOrder, bool IsActive);

public class AdminFaqHandler(IApplicationDbContext db, AuditService audit)
{
    public async Task<ApiResponse<IReadOnlyList<FaqItemDto>>> GetAllAsync(CancellationToken ct)
    {
        var items = await db.FaqItems
            .OrderBy(f => f.SortOrder)
            .Select(f => new FaqItemDto(f.Id, f.QuestionKey, f.AnswerKey, f.SortOrder, f.IsActive, f.UpdatedAt))
            .ToListAsync(ct);
        return ApiResponse<IReadOnlyList<FaqItemDto>>.Ok(items);
    }

    public async Task<ApiResponse<FaqItemDto>> CreateAsync(UpsertFaqRequest req, Guid? adminId, CancellationToken ct)
    {
        var item = new FaqItem
        {
            QuestionKey = req.QuestionKey,
            AnswerKey   = req.AnswerKey,
            SortOrder   = req.SortOrder,
            IsActive    = req.IsActive
        };
        db.FaqItems.Add(item);
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "CREATE", "FaqItem", item.Id.ToString(), null, req, ct: ct);
        return ApiResponse<FaqItemDto>.Ok(new FaqItemDto(item.Id, item.QuestionKey, item.AnswerKey, item.SortOrder, item.IsActive, item.UpdatedAt));
    }

    public async Task<ApiResponse<FaqItemDto>> UpdateAsync(Guid id, UpsertFaqRequest req, Guid? adminId, CancellationToken ct)
    {
        var item = await db.FaqItems.FindAsync([id], ct);
        if (item is null) return ApiResponse<FaqItemDto>.Fail("NOT_FOUND", "FAQ item not found.");
        var old = new { item.QuestionKey, item.AnswerKey, item.SortOrder, item.IsActive };
        item.QuestionKey = req.QuestionKey;
        item.AnswerKey   = req.AnswerKey;
        item.SortOrder   = req.SortOrder;
        item.IsActive    = req.IsActive;
        item.UpdatedAt   = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "UPDATE", "FaqItem", id.ToString(), old, req, ct: ct);
        return ApiResponse<FaqItemDto>.Ok(new FaqItemDto(item.Id, item.QuestionKey, item.AnswerKey, item.SortOrder, item.IsActive, item.UpdatedAt));
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, Guid? adminId, CancellationToken ct)
    {
        var item = await db.FaqItems.FindAsync([id], ct);
        if (item is null) return ApiResponse<object>.Fail("NOT_FOUND", "FAQ item not found.");
        db.FaqItems.Remove(item);
        await db.SaveChangesAsync(ct);
        await audit.LogAsync(adminId, "DELETE", "FaqItem", id.ToString(), item, ct: ct);
        return ApiResponse<object>.Ok(new { deleted = true });
    }
}
