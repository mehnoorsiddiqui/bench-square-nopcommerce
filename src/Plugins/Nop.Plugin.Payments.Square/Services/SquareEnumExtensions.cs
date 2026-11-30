using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts wire values to the SDK's type-safe enums
/// </summary>
internal static class SquareEnumExtensions
{
    /// <summary>
    /// Resolves a currency code to the SDK's currency enum
    /// </summary>
    /// <param name="value">Currency code</param>
    /// <returns>The currency</returns>
    /// <exception cref="NopException">The currency is not declared by the SDK</exception>
    public static Currency ToCurrency(this string value)
    {
        return Currency.TryGetKnownValue(value, out var currency)
            ? currency
            : throw new NopException($"The {value} currency is not supported by the Square");
    }

    /// <summary>
    /// Resolves a two-letter ISO code to the SDK's country enum; null when the SDK does not declare it
    /// </summary>
    /// <param name="value">Two-letter ISO country code</param>
    /// <returns>The country; null when the code is not declared by the SDK</returns>
    public static Country ToCountry(this string value)
    {
        return Country.TryGetKnownValue(value, out var country) ? country : null;
    }
}
