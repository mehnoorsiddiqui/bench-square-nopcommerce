using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts raw wire values to the type-safe enums the Square SDK declares
/// </summary>
internal static class SquareEnumHelper
{
    /// <summary>
    /// Resolves a currency code to the Square currency enum
    /// </summary>
    /// <param name="code">ISO 4217 currency code</param>
    /// <returns>The currency; null when no code is supplied</returns>
    public static Currency ToCurrency(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        if (Currency.TryGetKnownValue(code, out var currency))
            return currency;

        throw new NopException($"The {code} currency is not supported by Square");
    }

    /// <summary>
    /// Resolves a two-letter country code to the Square country enum
    /// </summary>
    /// <param name="code">Two-letter ISO country code</param>
    /// <returns>The country; null when the code is not a known Square country</returns>
    public static Country ToCountry(string code) =>
        Country.TryGetKnownValue(code, out var country) ? country : null;
}
