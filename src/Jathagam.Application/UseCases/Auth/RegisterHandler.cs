using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Auth;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Entities;
using Jathagam.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Auth;

public class RegisterHandler(
    IApplicationDbContext db,
    IPasswordService passwordService,
    IJwtService jwtService)
{
    public async Task<ApiResponse<AuthResponseDto>> HandleAsync(RegisterRequestDto request, CancellationToken ct)
    {
        var emailExists = await db.Users
            .AnyAsync(u => u.Email == request.Email.ToLower() && u.DeletedAt == null, ct);

        if (emailExists)
            return ApiResponse<AuthResponseDto>.Fail("EMAIL_TAKEN", "An account with this email already exists.");

        var user = new User
        {
            Email = request.Email.ToLower().Trim(),
            PasswordHash = passwordService.Hash(request.Password),
            DisplayName = request.DisplayName.Trim(),
            Role = UserRole.User,
            IsActive = true
        };

        db.Users.Add(user);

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
