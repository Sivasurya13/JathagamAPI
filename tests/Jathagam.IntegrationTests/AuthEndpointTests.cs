using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace Jathagam.IntegrationTests;

public class AuthEndpointTests(JathagamApiFactory factory)
    : IClassFixture<JathagamApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static readonly JsonSerializerOptions _json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [Fact]
    public async Task Register_WithValidData_ReturnsSuccess()
    {
        var payload = new
        {
            displayName = "Integration Test User",
            email       = $"test_{Guid.NewGuid():N}@example.com",
            password = "P@ssw0rd123!"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("accessToken");
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
    {
        var email = $"dup_{Guid.NewGuid():N}@example.com";
        var payload = new { displayName = "First", email, password = "P@ssw0rd123!" };

        var first = await _client.PostAsJsonAsync("/api/v1/auth/register", payload);
        first.StatusCode.Should().Be(HttpStatusCode.Created, "first registration must persist user for duplicate check");

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokens()
    {
        var email    = $"login_{Guid.NewGuid():N}@example.com";
        var password = "P@ssw0rd123!";

        await _client.PostAsJsonAsync("/api/v1/auth/register",
            new { displayName = "Login Tester", email, password });

        var response = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new { email, password });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("accessToken");
        body.Should().Contain("refreshToken");
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        var email = $"badpw_{Guid.NewGuid():N}@example.com";
        await _client.PostAsJsonAsync("/api/v1/auth/register",
            new { displayName = "Bad Password", email, password = "P@ssw0rd123!" });

        var response = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new { email, password = "WrongPass!" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task HealthCheck_Returns200()
    {
        var response = await _client.GetAsync("/health");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
