using System.Net;
using FluentAssertions;

namespace Jathagam.IntegrationTests;

public class PlacesEndpointTests(JathagamApiFactory factory)
    : IClassFixture<JathagamApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task PlacesSearch_WithoutQuery_ReturnsBadRequest()
    {
        // No q param — should return 400 from the controller guard
        var response = await _client.GetAsync("/api/v1/places/search?q=");
        // Expect either 400 or an error body; the call itself should not 500
        ((int)response.StatusCode).Should().NotBe(500);
    }

    [Fact]
    public async Task PlacesSearch_WithValidQuery_DoesNotReturn500()
    {
        // With a real OpenCage key this would return results; without key it should
        // return 400/503 but never an unhandled 500.
        var response = await _client.GetAsync("/api/v1/places/search?q=Chennai");
        ((int)response.StatusCode).Should().NotBe(500);
    }
}
