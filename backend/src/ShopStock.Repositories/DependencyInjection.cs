using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopStock.Repositories.Common;
using ShopStock.Repositories.Data;
using ShopStock.Repositories.Entities;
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

        // Identity owns the users table: password hashing, unique email, concurrency stamp (ADR-0007).
        // "Core" = no cookies and no login pages; the API signs people in with its own tokens.
        services
            .AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = string.Empty; // the user name is the email, checked as an email

                // Length matters more than forced symbols, which mostly lead to "Password1!" (NIST SP 800-63B).
                options.Password.RequiredLength = PasswordPolicy.MinLength;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<ShopStockDbContext>();

        services.AddHealthChecks().AddDbContextCheck<ShopStockDbContext>("database");

        return services;
    }
}
