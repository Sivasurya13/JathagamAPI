using System.Text.Json;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Entities;

namespace Jathagam.Application.Services;

/// <summary>
/// Writes structured audit log entries to the AdminAuditLog table.
/// Called by admin handlers after any mutating operation.
/// </summary>
public class AuditService(IApplicationDbContext db)
{
    public async Task LogAsync(
        Guid? userId,
        string action,
        string entityType,
        string entityId,
        object? oldValue = null,
        object? newValue = null,
        string? ipAddress = null,
        CancellationToken ct = default)
    {
        var entry = new AdminAuditLog
        {
            UserId       = userId,
            Action       = action,
            EntityType   = entityType,
            EntityId     = entityId,
            OldValueJson = oldValue is null ? null : JsonSerializer.Serialize(oldValue),
            NewValueJson = newValue is null ? null : JsonSerializer.Serialize(newValue),
            IpAddress    = ipAddress ?? string.Empty,
        };

        db.AdminAuditLogs.Add(entry);
        await db.SaveChangesAsync(ct);
    }
}
