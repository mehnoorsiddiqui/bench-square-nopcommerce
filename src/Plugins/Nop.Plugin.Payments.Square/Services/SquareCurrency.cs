using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts currency codes to the Square SDK currency type
/// </summary>
public static class SquareCurrency
{
    /// <summary>
    /// Gets the SDK currency for an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The SDK currency</returns>
    /// <exception cref="NopException">The SDK does not declare the currency, so a request cannot carry it</exception>
    public static Currency FromCode(string code)
    {
        if (!string.IsNullOrEmpty(code) && Currency.TryGetKnownValue(code.ToUpperInvariant(), out var currency))
            return currency;

        throw new NopException($"The {code} currency is not supported by the Square");
    }
}
