using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ShopStock.Repositories.Data.Conversions;

/// <summary>
/// Stores a C# enum as readable snake_case text (ReturnHold → "return_hold"), as ADR-0003 decides.
/// </summary>
public sealed class SnakeCaseEnumConverter<TEnum>() : ValueConverter<TEnum, string>(
    value => ToDatabase[value],
    value => FromDatabase[value])
    where TEnum : struct, Enum
{
    private static readonly Dictionary<TEnum, string> ToDatabase = Enum.GetValues<TEnum>()
        .ToDictionary(value => value, value => JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString()));

    private static readonly Dictionary<string, TEnum> FromDatabase = ToDatabase
        .ToDictionary(pair => pair.Value, pair => pair.Key);

    /// <summary>The stored text of one value, for hand-written SQL.</summary>
    public static string ToText(TEnum value) => ToDatabase[value];

    /// <summary>SQL for a CHECK constraint that allows only the enum's values, e.g. <c>type IN ('sellable', …)</c>.</summary>
    public static string CheckSql(string column) =>
        $"{column} IN ({string.Join(", ", ToDatabase.Values.Select(value => $"'{value}'"))})";
}
