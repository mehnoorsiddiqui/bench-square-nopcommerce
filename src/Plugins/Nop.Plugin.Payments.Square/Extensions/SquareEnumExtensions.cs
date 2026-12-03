using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts nopCommerce codes to the Square SDK's typed enums
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Converts an ISO 4217 currency code to the SDK's currency value
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>The SDK currency value</returns>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Converts a two-letter ISO country code to the SDK's country value
    /// </summary>
    /// <param name="twoLetterIsoCode">Two-letter ISO country code</param>
    /// <returns>The SDK country value; null when the SDK does not declare the code</returns>
    public static Country? ToSquareCountry(this string twoLetterIsoCode)
    {
        return Country.TryGetKnownValue(twoLetterIsoCode, out var country) ? country : null;
    }

    #endregion
}
