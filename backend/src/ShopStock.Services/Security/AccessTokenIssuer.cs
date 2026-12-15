using System.Globalization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ShopStock.Repositories.Entities;

namespace ShopStock.Services.Security;

public interface IAccessTokenIssuer
{
    /// <summary>A signed JWT that says who the user is and which role they have, until it expires.</summary>
    AccessToken Issue(User user);
}

public readonly record struct AccessToken(string Value, DateTime ExpiresAt);

public sealed class AccessTokenIssuer(IOptions<JwtOptions> options, TimeProvider clock) : IAccessTokenIssuer
{
    public const string NameClaim = "name";
    public const string RoleClaim = "role";

    private static readonly JsonWebTokenHandler Handler = new();

    public AccessToken Issue(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var jwt = options.Value;
        var now = clock.GetUtcNow().UtcDateTime;
        var expiresAt = now + SessionLifetimes.AccessToken;

        var token = Handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            // A JWT is signed, not encrypted: anyone holding it can read this. Only what the API needs goes in.
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(CultureInfo.InvariantCulture),
                [NameClaim] = user.FullName,
                [RoleClaim] = user.Role.ToString(),
            },
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(jwt.GetSigningKeyBytes()), SecurityAlgorithms.HmacSha256),
        });

        return new AccessToken(token, expiresAt);
    }
}
