using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopStock.Repositories;
using ShopStock.Services.Implementations;
using ShopStock.Services.Interfaces;

namespace ShopStock.Services;

public static class DependencyInjection
{
    /// <summary>Registers the service layer and, below it, the repository layer.</summary>
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRepositories(configuration);

        // Injected instead of DateTime.UtcNow, so tests can control the clock.
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<IWarehouseService, WarehouseService>();

        return services;
    }
}
