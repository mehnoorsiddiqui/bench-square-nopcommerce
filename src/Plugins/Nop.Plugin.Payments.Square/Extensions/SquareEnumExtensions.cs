using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts store codes into the Square SDK's typed values
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Gets the Square currency for an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code (case-insensitive)</param>
    /// <returns>Square currency</returns>
    /// <exception cref="NopException">Square does not know the currency</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (!Currency.TryGetKnownValue(currencyCode?.ToUpperInvariant(), out var currency) || currency is null)
            throw new NopException($"The {currencyCode} currency is not supported by the Square");

        return currency;
    }

    /// <summary>
    /// Gets the Square country for an ISO 3166 two-letter country code
    /// </summary>
    /// <param name="countryCode">Two-letter country code (case-insensitive)</param>
    /// <returns>Square country; null when the code is empty or Square does not know it</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        return Country.TryGetKnownValue(countryCode.ToUpperInvariant(), out var country) ? country : null;
    }

    #endregion
}
