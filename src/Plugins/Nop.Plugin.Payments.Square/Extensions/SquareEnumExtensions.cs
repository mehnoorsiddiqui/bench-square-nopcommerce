using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts store values into the typed values the Square SDK sends
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Gets the Square currency for an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code, as stored in nopCommerce</param>
    /// <returns>Square currency</returns>
    /// <exception cref="NopException">Square does not know the currency</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (!Currency.TryGetKnownValue(currencyCode, out var currency))
            throw new NopException($"The {currencyCode} currency is not supported by the Square");

        return currency;
    }

    /// <summary>
    /// Gets the Square country for an ISO 3166 alpha-2 country code
    /// </summary>
    /// <param name="countryCode">Country code, as stored in nopCommerce</param>
    /// <returns>Square country; null when Square does not know the country</returns>
    public static Country ToSquareCountryOrNull(this string countryCode)
    {
        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
    }

    #endregion
}
