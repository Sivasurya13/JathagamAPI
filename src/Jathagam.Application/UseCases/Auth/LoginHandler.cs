using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Auth;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Auth;

public class LoginHandler(
    IApplicationDbContext db,
    IPasswordService passwordService,
    IJwtService jwtService)
{
    public async Task<ApiResponse<AuthResponseDto>> HandleAsync(LoginRequestDto request, CancellationToken ct)
    {
        var user = await db.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower() && u.DeletedAt == null, ct);

        if (user is null || !passwordService.Verify(request.Password, user.PasswordHash))
            return ApiResponse<AuthResponseDto>.Fail("INVALID_CREDENTIALS", "Invalid email or password.");

        if (!user.IsActive)
            return ApiResponse<AuthResponseDto>.Fail("ACCOUNT_DISABLED", "This account has been disabled.");

        user.LastLoginAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        var rawToken = jwtService.GenerateRefreshToken();
        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = rawToken,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };

        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync(ct);

        var accessToken = jwtService.GenerateAccessToken(user.Id, user.Email, user.Role);
        var expiresAt = DateTime.UtcNow.AddMinutes(60);

        return ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto(
            accessToken,
            rawToken,
            expiresAt,
            new UserInfoDto(user.Id, user.Email, user.DisplayName, user.Role.ToString())
        ));
    }
}
