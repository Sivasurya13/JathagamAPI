using FluentValidation;
using Jathagam.Api.Middleware;
using Jathagam.Application.Interfaces;
using Jathagam.Application.DTOs.Auth;
using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Services;
using Jathagam.Application.UseCases.Admin;
using Jathagam.Application.UseCases.Auth;
using Jathagam.Application.UseCases.Jathagam;
using Jathagam.Application.UseCases.Translations;
using Jathagam.Application.Validators;
using Jathagam.Infrastructure.Extensions;
using Jathagam.Persistence;
using Jathagam.Services.Astrology;
using Jathagam.Services.Predictions;
using Jathagam.Persistence.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ── Serilog ──────────────────────────────────────────────────────────────────
builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

// ── Controllers ──────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ── Swagger / OpenAPI ─────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Jathagam API",
        Version = "v1",
        Description = "Tamil Jathagam web application API"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ── Persistence ───────────────────────────────────────────────────────────────
// Integration tests run with ASPNETCORE_ENVIRONMENT=Testing (WebApplicationFactory).
// Use InMemory there only — never stack Npgsql + InMemory on the same DbContextOptions.
if (builder.Environment.IsEnvironment("Testing"))
{
    // Name must be fixed for this host instance. Putting Guid.NewGuid() *inside*
    // the AddDbContext lambda can run per-options-build → a new InMemory store
    // per request → auth / duplicate-email tests see an empty DB every time.
    var inMemoryName = $"Jathagam_Integration_{Guid.NewGuid():N}";
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
    {
        options.UseInMemoryDatabase(inMemoryName);
        options.UseSnakeCaseNamingConvention();
    });
    builder.Services.AddScoped<IApplicationDbContext>(sp =>
        sp.GetRequiredService<ApplicationDbContext>());
}
else
{
    builder.Services.AddPersistence(builder.Configuration);
}

// ── Infrastructure (auth, geocoding) ─────────────────────────────────────────
builder.Services.AddInfrastructure(builder.Configuration);

// ── Astrology Engine (Phase 3 — SwissEphNet) ─────────────────────────────────
builder.Services.AddAstrologyEngine();

// ── Prediction Engine (Phase 5 — rules-based) ────────────────────────────────
builder.Services.AddPredictionEngine();

// ── Application use case handlers ─────────────────────────────────────────────
builder.Services.AddScoped<RegisterHandler>();
builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<RefreshTokenHandler>();
builder.Services.AddScoped<CalculateJathagamHandler>();
builder.Services.AddScoped<SaveJathagamHandler>();
builder.Services.AddScoped<GetJathagamHandler>();
builder.Services.AddScoped<GeneratePdfHandler>();
builder.Services.AddScoped<GetTranslationsHandler>();

// ── Admin handlers ────────────────────────────────────────────────────────────
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<AdminDashboardHandler>();
builder.Services.AddScoped<AdminTranslationsHandler>();
builder.Services.AddScoped<AdminFaqHandler>();
builder.Services.AddScoped<AdminRemediesHandler>();
builder.Services.AddScoped<AdminSeoHandler>();

// ── FluentValidation ─────────────────────────────────────────────────────────
builder.Services.AddScoped<IValidator<RegisterRequestDto>, RegisterRequestValidator>();
builder.Services.AddScoped<IValidator<LoginRequestDto>, LoginRequestValidator>();
builder.Services.AddScoped<IValidator<BirthInputDto>, BirthInputValidator>();

// ── CORS ──────────────────────────────────────────────────────────────────────
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// ── Rate Limiting ─────────────────────────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("calculate", limiterOptions =>
    {
        limiterOptions.PermitLimit = builder.Configuration.GetValue("RateLimit:CalculatePermitLimit", 10);
        limiterOptions.Window = TimeSpan.FromSeconds(
            builder.Configuration.GetValue("RateLimit:CalculateWindowSeconds", 60));
        limiterOptions.QueueLimit = 0;
    });

    options.AddFixedWindowLimiter("places", limiterOptions =>
    {
        limiterOptions.PermitLimit = builder.Configuration.GetValue("RateLimit:PlacesPermitLimit", 30);
        limiterOptions.Window = TimeSpan.FromSeconds(
            builder.Configuration.GetValue("RateLimit:PlacesWindowSeconds", 60));
        limiterOptions.QueueLimit = 2;
    });

    options.AddFixedWindowLimiter("global", limiterOptions =>
    {
        limiterOptions.PermitLimit = builder.Configuration.GetValue("RateLimit:GeneralPermitLimit", 100);
        limiterOptions.Window = TimeSpan.FromSeconds(
            builder.Configuration.GetValue("RateLimit:GeneralWindowSeconds", 60));
        limiterOptions.QueueLimit = 5;
    });
});

// ── Response caching ──────────────────────────────────────────────────────────
builder.Services.AddResponseCaching();

// ── Health checks ─────────────────────────────────────────────────────────────
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>("database");

var app = builder.Build();

// ── Middleware pipeline ───────────────────────────────────────────────────────
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms";
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Jathagam API v1");
        c.RoutePrefix = "swagger";
    });
}

// TestServer / WebApplicationFactory uses HTTP only; HTTPS redirection breaks some clients.
if (!app.Environment.IsEnvironment("Testing"))
    app.UseHttpsRedirection();

app.UseCors();
app.UseRateLimiter();
app.UseResponseCaching();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

// ── Auto-migrate on startup in development ───────────────────────────────────
if (app.Environment.IsDevelopment())
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var canConnect = await db.Database.CanConnectAsync(cts.Token);
        if (!canConnect)
        {
            Log.Warning("Database is not reachable at startup. API will start without running migrations.");
        }
        else
        {
            await db.Database.MigrateAsync(cts.Token);
            Log.Information("Database migrated successfully.");
        }
    }
    catch (OperationCanceledException)
    {
        Log.Warning("Database migration timed out during startup. API will continue without blocking startup.");
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Database migration failed during startup. API will continue running.");
    }
}

Log.Information("Jathagam API starting on {Environment}", app.Environment.EnvironmentName);
app.Run();

// Exposes the implicit Program class for WebApplicationFactory in integration tests
public partial class Program { }
