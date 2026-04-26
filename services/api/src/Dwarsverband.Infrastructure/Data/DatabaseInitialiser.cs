using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Dwarsverband.Infrastructure.Data;

public static class DatabaseInitialiser
{
    public static async Task InitialiseDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DwarsverbandDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DwarsverbandDbContext>>();

        try
        {
            await db.Database.EnsureCreatedAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Database initialisation failed. The API can still start, but persistence will be unavailable until Postgres is reachable.");
        }
    }
}
