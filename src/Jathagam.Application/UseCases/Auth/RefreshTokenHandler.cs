using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Auth;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Auth;

public class RefreshTokenHandler(
    IApplicationDbContext db,
    IJwtService jwtService)
{
    public async Task<ApiResponse<AuthResponseDto>> HandleAsync(RefreshRequestDto request, CancellationToken ct)
    {
        var tokenRecord = await db.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.TokenHash == request.RefreshToken, ct);

        if (tokenRecord is null || !tokenRecord.IsActive || tokenRecord.User.DeletedAt != null)
            return ApiResponse<AuthResponseDto>.Fail("INVALID_TOKEN", "Refresh token is invalid or expired.");

        // Rotate: revoke old, issue new
        tokenRecord.RevokedAt = DateTime.UtcNow;

        var rawToken = jwtService.GenerateRefreshToken();
        var newRefreshToken = new RefreshToken
        {
            UserId = tokenRecord.UserId,
            TokenHash = rawToken,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };

        db.RefreshTokens.Add(newRefreshToken);
        await db.SaveChangesAsync(ct);

        var accessToken = jwtService.GenerateAccessToken(
            tokenRecord.User.Id,
            tokenRecord.User.Email,
            tokenRecord.User.Role);

        return ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto(
            accessToken,
            rawToken,
            DateTime.UtcNow.AddMinutes(60),
            new UserInfoDto(tokenRecord.User.Id, tokenRecord.User.Email, tokenRecord.User.DisplayName, tokenRecord.User.Role.ToString())
        ));
    }
}
