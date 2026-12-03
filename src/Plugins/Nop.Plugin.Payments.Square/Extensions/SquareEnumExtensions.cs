using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Resolves an ISO 4217 currency code to the Square currency
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>The Square currency; null when no code is given</returns>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Resolves an ISO 3166-1-alpha-2 country code to the Square country
    /// </summary>
    /// <param name="countryCode">ISO 3166-1-alpha-2 country code</param>
    /// <returns>The Square country; null when no code is given or Square does not declare it</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
    }

    #endregion
}
