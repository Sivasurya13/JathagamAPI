using Jathagam.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Jathagam.Services.Astrology;

/// <summary>
/// Registers the real astrology engine implementation with the DI container.
/// Call this from Program.cs after AddInfrastructure() to replace the stub.
/// </summary>
public static class AstrologyServiceExtensions
{
    public static IServiceCollection AddAstrologyEngine(this IServiceCollection services)
    {
        // Scoped because SwissEph is IDisposable and allocated per-request inside the engine
        services.AddScoped<IAstrologyEngine, AstrologyEngine>();
        return services;
    }
}
