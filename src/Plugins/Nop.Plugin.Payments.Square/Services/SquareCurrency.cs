using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts store currency codes to Square currencies
/// </summary>
public static class SquareCurrency
{
    /// <summary>
    /// Gets the Square currency for an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code, e.g. "USD"; null when no currency is set</param>
    /// <returns>The Square currency; null when no currency code is passed</returns>
    /// <exception cref="NopException">Square does not support the currency</exception>
    public static Currency Parse(string currencyCode)
    {
        if (currencyCode == null)
            return null;

        if (!Currency.TryGetKnownValue(currencyCode, out var currency))
            throw new NopException($"The {currencyCode} currency is not supported by the Square");

        return currency;
    }
}
