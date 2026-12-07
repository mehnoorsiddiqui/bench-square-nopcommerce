using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts ISO codes kept by the store into the Square SDK's currency and country values
/// </summary>
public static class SquareCodeExtensions
{
    #region Methods

    /// <summary>
    /// Gets the Square currency for an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>Square currency</returns>
    /// <exception cref="NopException">The currency is not one Square declares</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (!Currency.TryGetKnownValue(currencyCode?.ToUpperInvariant(), out var currency) || currency is null)
            throw new NopException($"The {currencyCode} currency is not supported by the Square");

        return currency;
    }

    /// <summary>
    /// Gets the Square country for an ISO 3166-1 alpha-2 country code
    /// </summary>
    /// <param name="countryCode">ISO 3166-1 alpha-2 country code</param>
    /// <returns>Square country; null when the code is empty or not one Square declares</returns>
    public static Country ToSquareCountryOrNull(this string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        return Country.TryGetKnownValue(countryCode.ToUpperInvariant(), out var country) ? country : null;
    }

    #endregion
}
