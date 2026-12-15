using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace ShopStock.Services.Security;

internal static class RefreshTokenSecret
{
    /// <summary>256 random bits as URL-safe text: impossible to guess.</summary>
    public static string Generate() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    /// <summary>
    /// What the database stores. Plain SHA-256 is enough here: unlike a password, the token is random,
    /// so there is nothing to guess and no need for a slow hash.
    /// </summary>
    public static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
