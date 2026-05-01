using Jathagam.Application.Interfaces;

namespace Jathagam.Infrastructure.Auth;

public class PasswordService : IPasswordService
{
    public string Hash(string plainPassword) =>
        BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 12);

    public bool Verify(string plainPassword, string hash) =>
        BCrypt.Net.BCrypt.Verify(plainPassword, hash);
}
