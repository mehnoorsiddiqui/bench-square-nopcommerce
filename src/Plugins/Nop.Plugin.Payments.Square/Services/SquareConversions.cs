using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts nopCommerce values to the Square SDK's enum types
/// </summary>
public static class SquareConversions
{
    /// <summary>
    /// Converts an ISO 4217 currency code to the SDK's currency
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The currency</returns>
    /// <exception cref="NopException">The currency is not one Square supports</exception>
    public static Currency ToCurrency(string code)
    {
        if (!Currency.TryGetKnownValue(code?.ToUpperInvariant(), out var currency))
            throw new NopException($"The {code} currency is not supported by the Square");

        return currency;
    }

    /// <summary>
    /// Converts a two-letter ISO country code to the SDK's country
    /// </summary>
    /// <param name="code">Country code</param>
    /// <returns>The country; null when Square does not know the code</returns>
    public static Country ToCountryOrNull(string code)
    {
        return Country.TryGetKnownValue(code?.ToUpperInvariant(), out var country) ? country : null;
    }
}
