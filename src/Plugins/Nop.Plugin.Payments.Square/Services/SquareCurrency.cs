using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts ISO 4217 currency codes to the Square SDK currency type
/// </summary>
public static class SquareCurrency
{
    /// <summary>
    /// Gets the Square currency for the ISO 4217 code
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>The Square currency</returns>
    /// <exception cref="NopException">The code is not a currency the SDK declares</exception>
    public static Currency ToSquareCurrency(string currencyCode)
    {
        if (!string.IsNullOrEmpty(currencyCode) && Currency.TryGetKnownValue(currencyCode.ToUpperInvariant(), out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }
}
