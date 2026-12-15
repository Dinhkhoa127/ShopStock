namespace ShopStock.Repositories.Common;

/// <summary>One place for the password limits, used by Identity and by the request validation.</summary>
public static class PasswordPolicy
{
    public const int MinLength = 8;

    /// <summary>Hashing is slow on purpose, so an endless password would be a cheap way to load the server.</summary>
    public const int MaxLength = 128;
}
