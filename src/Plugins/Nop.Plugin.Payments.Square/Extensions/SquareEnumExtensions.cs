using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts store codes into the typed values Square models declare
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Gets the Square currency for an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code, e.g. "USD"</param>
    /// <returns>The Square currency</returns>
    /// <exception cref="NopException">Square does not know the currency</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (Currency.TryGetKnownValue(currencyCode?.Trim().ToUpperInvariant(), out var currency) && currency is not null)
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country for an ISO 3166-1 alpha-2 country code
    /// </summary>
    /// <param name="countryCode">Two-letter country code, e.g. "US"</param>
    /// <returns>The Square country; null when the code is empty or Square does not know it</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        return Country.TryGetKnownValue(countryCode?.Trim().ToUpperInvariant(), out var country) ? country : null;
    }

    #endregion
}
