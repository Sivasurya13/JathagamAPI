using System.Text;
using Jathagam.Application.Interfaces;
using Jathagam.Infrastructure.Auth;
using Jathagam.Infrastructure.Geocoding;
using Jathagam.Infrastructure.Pdf;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Jathagam.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordService, PasswordService>();

        // IAstrologyEngine registered via AddAstrologyEngine() in Program.cs (Phase 3+)
        // IPredictionEngine registered via AddPredictionEngine() in Program.cs (Phase 5+)

        services.AddScoped<IPdfService, JathagamPdfService>();

        // Geocoding — OpenCage primary, Nominatim fallback
        services.AddHttpClient<OpenCageGeocodingService>(client =>
        {
            var baseUrl = configuration["OpenCage:BaseUrl"]
                ?? "https://api.opencagedata.com/geocode/v1/";
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddHttpClient<NominatimGeocodingService>(client =>
        {
            client.BaseAddress = new Uri("https://nominatim.openstreetmap.org/");
            client.DefaultRequestHeaders.Add("User-Agent", "JathagamApp/1.0 (Tamil Jathagam)");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddTransient<IGeocodingService, CompositeGeocodingService>();

        // JWT authentication middleware
        var jwtSecret = configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("Jwt:Secret is not configured.");
        var jwtIssuer = configuration["Jwt:Issuer"] ?? "jathagam-api";
        var jwtAudience = configuration["Jwt:Audience"] ?? "jathagam-app";

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = jwtAudience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        return services;
    }
}
