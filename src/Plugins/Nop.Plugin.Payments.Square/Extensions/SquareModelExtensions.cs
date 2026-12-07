using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

public static class SquareModelExtensions
{
    #region Methods

    /// <summary>
    /// Converts an ISO 4217 currency code to the SDK's currency value
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>The SDK currency; null when no code is supplied</returns>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Converts an ISO 3166 two-letter country code to the SDK's country value
    /// </summary>
    /// <param name="countryCode">Country code</param>
    /// <returns>The SDK country; null when no code is supplied or the code is not known</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
    }

    #endregion
}
