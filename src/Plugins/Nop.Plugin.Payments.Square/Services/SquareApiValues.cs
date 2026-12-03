using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts nopCommerce currency and country codes to the Square SDK's typed values
/// </summary>
internal static class SquareApiValues
{
    /// <summary>
    /// Converts an ISO currency code to the SDK's currency value
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>The currency value</returns>
    public static Currency ToCurrency(string currencyCode)
    {
        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Converts an ISO country code to the SDK's country value
    /// </summary>
    /// <param name="countryCode">ISO 3166-1 alpha-2 country code</param>
    /// <returns>The country value; null when the code is not a known country</returns>
    public static Country ToCountry(string countryCode)
    {
        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
    }
}
