using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Resolves the ISO codes nopCommerce works with to the SDK's enum values
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Gets the SDK currency of an ISO 4217 code. The SDK cannot hold a code it does not declare
    /// </summary>
    /// <param name="currencyCode">Currency code, e.g. "USD"</param>
    /// <returns>The SDK currency</returns>
    /// <exception cref="NopException">The SDK does not declare the currency</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (!Currency.TryGetKnownValue(currencyCode?.ToUpperInvariant(), out var currency))
            throw new NopException($"The {currencyCode} currency is not supported by the Square");

        return currency;
    }

    /// <summary>
    /// Gets the SDK country of an ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="countryCode">Country code, e.g. "US"</param>
    /// <returns>The SDK country; null when the SDK does not declare it</returns>
    public static Country ToSquareCountry(this string countryCode)
    {
        return Country.TryGetKnownValue(countryCode?.ToUpperInvariant(), out var country) ? country : null;
    }

    #endregion
}
