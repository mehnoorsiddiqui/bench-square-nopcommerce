using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts the string codes nopCommerce stores to the SDK's enum values
/// </summary>
public static class SquareEnumExtensions
{
    /// <summary>
    /// Resolves a currency code to its Square currency
    /// </summary>
    /// <param name="code">ISO 4217 currency code</param>
    /// <returns>The Square currency</returns>
    public static Currency ToCurrency(this string code)
    {
        if (Currency.TryGetKnownValue(code, out var currency))
            return currency;

        throw new NopException($"The {code} currency is not supported by the Square");
    }

    /// <summary>
    /// Resolves a country code to its Square country; null when Square does not declare it
    /// </summary>
    /// <param name="code">ISO 3166-1-alpha-2 country code</param>
    /// <returns>The Square country, or null</returns>
    public static Country ToCountryOrNull(this string code) =>
        Country.TryGetKnownValue(code, out var country) ? country : null;
}
