using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts store codes to the values Square declares
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Gets the Square currency of an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>Square currency; null when no code is passed</returns>
    /// <exception cref="NopException">Square does not declare the currency</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        if (!Currency.TryGetKnownValue(currencyCode.ToUpperInvariant(), out var currency))
            throw new NopException($"The {currencyCode} currency is not supported by the Square");

        return currency;
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166 two-letter country code
    /// </summary>
    /// <param name="countryCode">ISO 3166 two-letter country code</param>
    /// <returns>Square country; null when no code is passed or Square does not declare the country</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        return Country.TryGetKnownValue(countryCode.ToUpperInvariant(), out var country) ? country : null;
    }

    #endregion
}
