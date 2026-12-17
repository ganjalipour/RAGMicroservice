using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
namespace VatanAI.Shared.Common.Data;

public static class IHostExtensions
{
    /// <summary>
    /// Apply EF Core migrations
    /// </summary>
    public static async Task MigrateDatabaseAsync<T>(this IHost app) where T : DbContext
    {
        var configuration = app.Services.GetRequiredService<IConfiguration>();
        var environment = app.Services.GetRequiredService<IHostEnvironment>();
        var logger = app.Services.GetRequiredService<ILogger<T>>();

        if (environment.IsProduction())
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<T>();
            await db.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully.");
        }
    }
}