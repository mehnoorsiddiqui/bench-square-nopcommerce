using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts nopCommerce codes to the values the Square SDK sends
/// </summary>
public static class SquareValues
{
    /// <summary>
    /// Gets the Square currency of an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>The Square currency; null when no code is passed</returns>
    /// <exception cref="NopException">Square does not support the currency</exception>
    public static Currency ToCurrency(string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        return Currency.TryGetKnownValue(currencyCode.ToUpperInvariant(), out var currency)
            ? currency
            : throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166 two-letter country code
    /// </summary>
    /// <param name="twoLetterIsoCode">Two-letter country code</param>
    /// <returns>The Square country; null when no code is passed or Square does not know the country</returns>
    public static Country ToCountry(string twoLetterIsoCode)
    {
        if (string.IsNullOrEmpty(twoLetterIsoCode))
            return null;

        return Country.TryGetKnownValue(twoLetterIsoCode.ToUpperInvariant(), out var country) ? country : null;
    }
}
