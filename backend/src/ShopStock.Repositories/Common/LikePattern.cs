namespace ShopStock.Repositories.Common;

internal static class LikePattern
{
    public const string EscapeCharacter = @"\";

    /// <summary>
    /// Turns what a user typed into a pattern for <c>ILIKE</c> that finds it anywhere in the text.
    /// <c>%</c> and <c>_</c> are wildcards in SQL, so they are escaped: searching "50%" must not match everything.
    /// </summary>
    /// <returns>Null when there is nothing to search for.</returns>
    public static string? Contains(string? text) =>
        string.IsNullOrWhiteSpace(text)
            ? null
            : $"%{text.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_")}%";
}
