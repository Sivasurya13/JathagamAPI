using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.TokenHash).IsRequired().HasMaxLength(512);
        builder.Property(r => r.ExpiresAt).IsRequired();

        builder.HasIndex(r => r.TokenHash);
        builder.HasIndex(r => new { r.UserId, r.ExpiresAt });

        // Filter to only active tokens; avoids cross-filter warning with soft-deleted users
        builder.HasQueryFilter(r => r.RevokedAt == null);

        builder.Ignore(r => r.IsRevoked);
        builder.Ignore(r => r.IsExpired);
        builder.Ignore(r => r.IsActive);
    }
}
