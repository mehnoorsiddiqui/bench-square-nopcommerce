using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts currency codes to the Square currency type
/// </summary>
public static class SquareCurrency
{
    /// <summary>
    /// Resolves an ISO 4217 currency code to the currency Square declares
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The Square currency</returns>
    public static Currency Resolve(string code)
    {
        if (!Currency.TryGetKnownValue(code, out var currency))
            throw new NopException($"The {code} currency is not supported by the Square");

        return currency;
    }
}
