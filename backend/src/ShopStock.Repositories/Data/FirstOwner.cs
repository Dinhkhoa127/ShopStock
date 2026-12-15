namespace ShopStock.Repositories.Data;

/// <summary>The account created in an empty database. Not a record: its text form must not show the password.</summary>
public sealed class FirstOwner(string email, string fullName, string temporaryPassword)
{
    public string Email { get; } = email;

    public string FullName { get; } = fullName;

    public string TemporaryPassword { get; } = temporaryPassword;
}
