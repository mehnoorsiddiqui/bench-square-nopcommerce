using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts nopCommerce codes to Square's string-backed enum values
/// </summary>
public static class SquareEnumExtensions
{
    /// <summary>
    /// Gets the Square currency of an ISO 4217 code
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>Square currency</returns>
    /// <exception cref="NopException">The code is not a currency Square declares</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166-1 alpha-2 code; null when Square does not declare it
    /// </summary>
    /// <param name="countryCode">ISO 3166-1 alpha-2 country code</param>
    /// <returns>Square country; null when the code is not declared</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
    }
}
