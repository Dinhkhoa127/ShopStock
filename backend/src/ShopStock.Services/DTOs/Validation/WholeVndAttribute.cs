using System.ComponentModel.DataAnnotations;

namespace ShopStock.Services.DTOs.Validation;

/// <summary>
/// A document amount in VND: zero or more, no decimals, at most 15 digits. Without this check PostgreSQL would
/// quietly round 1000.5 to fit <c>numeric(18,0)</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class WholeVndAttribute : ValidationAttribute
{
    private const decimal Max = 999_999_999_999_999m;

    // Null is fine here; [Required] is the one that refuses it.
    public override bool IsValid(object? value) =>
        value is null || (value is decimal amount && amount is >= 0 and <= Max && amount == decimal.Truncate(amount));
}
