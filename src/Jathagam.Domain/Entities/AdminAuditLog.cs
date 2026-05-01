using Jathagam.Domain.Common;

namespace Jathagam.Domain.Entities;

public class AdminAuditLog : BaseEntity
{
    public Guid? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? OldValueJson { get; set; }
    public string? NewValueJson { get; set; }
    public string IpAddress { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
