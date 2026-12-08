using Nop.Core;
using SquareCountry = Square.Models.Enums.Country;
using SquareCurrency = Square.Models.Enums.Currency;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts plain codes to the Square SDK's enum types (which have no public factory)
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Gets the Square currency of an ISO 4217 code
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>The Square currency</returns>
    /// <exception cref="NopException">The currency is not one Square knows</exception>
    public static SquareCurrency ToSquareCurrency(this string currencyCode)
    {
        if (!string.IsNullOrEmpty(currencyCode) && SquareCurrency.TryGetKnownValue(currencyCode.ToUpperInvariant(), out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="countryCode">Two-letter country code</param>
    /// <returns>The Square country; null when Square does not know the code</returns>
    public static SquareCountry ToSquareCountryOrNull(this string countryCode)
    {
        return !string.IsNullOrEmpty(countryCode) && SquareCountry.TryGetKnownValue(countryCode.ToUpperInvariant(), out var country)
            ? country
            : null;
    }

    #endregion
}
