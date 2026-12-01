using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts ISO codes held by the store into the Square SDK's typed codes
/// </summary>
public static class SquareCodeExtensions
{
    #region Methods

    /// <summary>
    /// Gets the Square currency of an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>The Square currency; null when no code is passed</returns>
    /// <exception cref="NopException">Square does not know the currency</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        if (Currency.TryGetKnownValue(currencyCode.ToUpperInvariant(), out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166-1 alpha-2 country code
    /// </summary>
    /// <param name="countryCode">Two-letter country code</param>
    /// <returns>The Square country; null when no code is passed or Square does not know the country</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        return Country.TryGetKnownValue(countryCode.ToUpperInvariant(), out var country) ? country : null;
    }

    #endregion
}
