using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts nopCommerce string codes to the Square SDK's enum types
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Converts an ISO 4217 currency code to the Square currency type
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>The Square currency; null when the code is not a known currency</returns>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        return Currency.GetKnownValues()
            .FirstOrDefault(known => string.Equals(known.Value, currencyCode, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Converts an ISO 3166-1 alpha-2 country code to the Square country type
    /// </summary>
    /// <param name="countryCode">Country code</param>
    /// <returns>The Square country; null when the code is not a known country</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        if (Country.TryGetKnownValue(countryCode, out var country))
            return country;

        return Country.GetKnownValues()
            .FirstOrDefault(known => string.Equals(known.Value, countryCode, StringComparison.OrdinalIgnoreCase));
    }

    #endregion
}
