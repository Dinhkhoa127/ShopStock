namespace ShopStock.Services.Mappings;

internal static class TextExtensions
{
    /// <summary>
    /// Trims an optional field and stores "nothing typed" as null. Without it two products with an empty barcode box
    /// would both have the barcode "" and clash on the unique index.
    /// </summary>
    public static string? TrimToNull(this string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    /// <summary>One spelling for codes people type by hand: " ao-01 " and "AO-01" are the same.</summary>
    public static string ToCode(this string text) => text.Trim().ToUpperInvariant();
}
