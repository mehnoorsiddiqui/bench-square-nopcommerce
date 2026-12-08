using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Turns the codes the store works with into the SDK's enums, which cannot be built from an undeclared value
/// </summary>
public static class SquareEnums
{
    /// <summary>
    /// Gets the SDK currency of an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code; null gives null</param>
    /// <returns>The currency</returns>
    /// <exception cref="NopException">The SDK does not declare the currency, so Square does not support it</exception>
    public static Currency ResolveCurrency(string code)
    {
        if (code == null)
            return null;

        return Currency.TryGetKnownValue(code, out var currency)
            ? currency
            : throw new NopException($"The {code} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the SDK country of an ISO 3166 two-letter code
    /// </summary>
    /// <param name="code">Country code</param>
    /// <returns>The country; null when the SDK does not declare it</returns>
    public static Country ResolveCountry(string code)
    {
        return Country.TryGetKnownValue(code, out var country) ? country : null;
    }
}
