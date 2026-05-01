namespace Jathagam.Application.DTOs.Auth;

public record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserInfoDto User
);

public record UserInfoDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Role
);

public record RefreshRequestDto(
    string RefreshToken
);
