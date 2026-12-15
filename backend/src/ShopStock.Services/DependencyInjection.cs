using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopStock.Repositories;
using ShopStock.Services.Implementations;
using ShopStock.Services.Interfaces;
using ShopStock.Services.Security;

namespace ShopStock.Services;

public static class DependencyInjection
{
    /// <summary>Registers the service layer and, below it, the repository layer.</summary>
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRepositories(configuration);

        // Injected instead of DateTime.UtcNow, so tests can control the clock.
        services.AddSingleton(TimeProvider.System);

        // Checked at start-up, so a missing key stops the deploy instead of failing the first sign-in.
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                jwt => jwt.GetSigningKeyBytes().Length >= JwtOptions.MinSigningKeyBytes,
                $"Jwt:SigningKey is missing or shorter than {JwtOptions.MinSigningKeyBytes} bytes. See backend/README.md, section 'Run locally'.")
            .Validate(jwt => jwt.Issuer.Length > 0 && jwt.Audience.Length > 0, "Jwt:Issuer and Jwt:Audience are required.")
            .ValidateOnStart();
        services.AddSingleton<IAccessTokenIssuer, AccessTokenIssuer>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IWarehouseService, WarehouseService>();

        return services;
    }
}
