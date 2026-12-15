using System.Text;

namespace ShopStock.Services.Security;

/// <summary>Section <c>Jwt</c> of the configuration.</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>HMAC-SHA256 needs a key at least as long as its 256-bit output.</summary>
    public const int MinSigningKeyBytes = 32;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    /// <summary>Secret. From user-secrets or an environment variable, never from appsettings (NFR-SEC-10).</summary>
    public string SigningKey { get; set; } = string.Empty;

    public byte[] GetSigningKeyBytes() => Encoding.UTF8.GetBytes(SigningKey);
}
