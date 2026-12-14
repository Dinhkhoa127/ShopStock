using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Implementations;
using ShopStock.Repositories.Interfaces;

namespace ShopStock.Repositories;

public static class DependencyInjection
{
    public const string ConnectionStringName = "ShopStock";

    public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        // Never in appsettings: user-secrets in development, an environment variable when deployed (NFR-SEC-10).
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is missing. See backend/README.md, section 'Run locally'.");

        // Scoped: one DbContext, and so one unit of work, per HTTP request.
        services.AddDbContext<ShopStockDbContext>(options => options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention());
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddHealthChecks().AddDbContextCheck<ShopStockDbContext>("database");

        return services;
    }
}
