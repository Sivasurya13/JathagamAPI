using System.Security.Claims;
using Jathagam.Domain.Enums;

namespace Jathagam.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(Guid userId, string email, UserRole role);
    string GenerateRefreshToken();
    ClaimsPrincipal? ValidateAccessToken(string token);
}
