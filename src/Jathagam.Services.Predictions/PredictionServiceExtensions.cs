using Jathagam.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Jathagam.Services.Predictions;

public static class PredictionServiceExtensions
{
    public static IServiceCollection AddPredictionEngine(this IServiceCollection services)
    {
        services.AddScoped<IPredictionEngine, PredictionEngine>();
        return services;
    }
}
