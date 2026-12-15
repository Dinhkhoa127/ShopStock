using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ShopStock.API.Authorization;
using ShopStock.Services.Security;

namespace ShopStock.API.Extensions;

internal static class SecurityExtensions
{
    /// <summary>Who are you (JWT access token), and may you do this (permission policies). ADR-0007.</summary>
    public static IServiceCollection AddApiSecurity(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.MapInboundClaims = false; // keep "sub" and "role" as they are in the token
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Issuer,
                    ValidAudience = jwt.Value.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(jwt.Value.GetSigningKeyBytes()),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.Zero, // the default adds 5 minutes to every token's life
                    NameClaimType = AccessTokenIssuer.NameClaim,
                    RoleClaimType = AccessTokenIssuer.RoleClaim,
                };
            });

        var authorization = services.AddAuthorizationBuilder()
            // Deny by default (NFR-SEC-03): an endpoint without any attribute still needs a signed-in user.
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        foreach (var (permission, roles) in Permissions.AllowedRoles)
        {
            authorization.AddPolicy(permission, policy => policy.RequireRole(roles.Select(role => role.ToString())));
        }

        return services;
    }

    /// <summary>The signed-in user's ID. Only call it on endpoints that need sign-in.</summary>
    public static long GetUserId(this ClaimsPrincipal principal) =>
        long.Parse(
            principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                ?? throw new InvalidOperationException("The access token has no 'sub' claim."),
            CultureInfo.InvariantCulture);
}
