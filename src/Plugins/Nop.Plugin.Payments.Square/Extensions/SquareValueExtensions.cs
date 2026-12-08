using Nop.Core;
using SquareEnums = Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Converts plugin values to the typed values the Square SDK expects
/// </summary>
public static class SquareValueExtensions
{
    /// <summary>
    /// Gets the Square currency of an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>Square currency</returns>
    /// <exception cref="NopException">The currency is not one Square accepts</exception>
    public static SquareEnums.Currency ToSquareCurrency(this string currencyCode)
    {
        if (SquareEnums.Currency.TryGetKnownValue(currencyCode?.ToUpperInvariant(), out var currency) && currency is not null)
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166-1 alpha-2 country code
    /// </summary>
    /// <param name="countryCode">Two-letter country code</param>
    /// <returns>Square country; null when Square does not know the code</returns>
    public static SquareEnums.Country ToSquareCountry(this string countryCode)
    {
        return SquareEnums.Country.TryGetKnownValue(countryCode?.ToUpperInvariant(), out var country) ? country : null;
    }
}
