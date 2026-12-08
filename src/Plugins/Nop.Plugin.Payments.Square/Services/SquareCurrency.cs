using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts between currency codes and Square's currency values
/// </summary>
public static class SquareCurrency
{
    /// <summary>
    /// Gets Square's currency for an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>Square currency; null when no code is passed</returns>
    /// <exception cref="NopException">Square does not support the currency</exception>
    public static Currency ToSquare(string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        return Currency.TryGetKnownValue(currencyCode.ToUpperInvariant(), out var currency)
            ? currency
            : throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the currency code of a Square currency
    /// </summary>
    /// <param name="currency">Square currency</param>
    /// <returns>Currency code; null when there is no currency</returns>
    public static string ToCode(Currency currency) => currency?.Value;
}
