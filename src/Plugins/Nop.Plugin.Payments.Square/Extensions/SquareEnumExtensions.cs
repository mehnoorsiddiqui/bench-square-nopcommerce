using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Resolves wire values to the SDK's type-safe enums
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Resolves a currency code to the Square currency
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>The Square currency; null when Square does not declare the code</returns>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        return Currency.TryGetKnownValue(currencyCode, out var currency) ? currency : null;
    }

    /// <summary>
    /// Resolves a two-letter country code to the Square country
    /// </summary>
    /// <param name="countryCode">ISO 3166-1-alpha-2 country code</param>
    /// <returns>The Square country; null when Square does not declare the code</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
    }

    #endregion
}
