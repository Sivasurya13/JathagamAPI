using Jathagam.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Jathagam.IntegrationTests;

/// <summary>
/// Boots the real API with <c>ASPNETCORE_ENVIRONMENT=Testing</c>.
/// <see cref="Program"/> switches EF Core to InMemory (see Program.cs) — no duplicate providers.
/// </summary>
public class JathagamApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseEnvironment("Testing");

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using (var scope = host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();
        }

        return host;
    }
}
