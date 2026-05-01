using Jathagam.Domain.Common;
using Jathagam.Domain.Enums;

namespace Jathagam.Domain.Entities;

public class User : SoftDeletableEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    public ICollection<SavedJathagam> SavedJathagams { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<AdminAuditLog> AuditLogs { get; set; } = [];
}
