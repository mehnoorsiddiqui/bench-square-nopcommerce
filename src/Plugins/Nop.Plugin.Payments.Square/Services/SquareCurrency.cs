using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts currency codes to the Square SDK currency type
/// </summary>
public static class SquareCurrency
{
    /// <summary>
    /// Gets the SDK currency of an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code, e.g. "USD"</param>
    /// <returns>The SDK currency</returns>
    /// <exception cref="NopException">The SDK does not declare the currency, so it cannot be sent</exception>
    public static Currency FromCode(string code)
    {
        if (!Currency.TryGetKnownValue(code, out var currency) || currency == null)
            throw new NopException($"The {code} currency is not supported by the Square");

        return currency;
    }
}
