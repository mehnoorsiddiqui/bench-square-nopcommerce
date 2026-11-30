using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts nopCommerce codes to the SDK's enum values
/// </summary>
public static class SquareValues
{
    /// <summary>
    /// Gets the SDK currency of an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The currency; null when the code is empty</returns>
    /// <exception cref="NopException">The SDK has no such currency</exception>
    public static Currency ToCurrency(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        return Currency.TryGetKnownValue(code.ToUpperInvariant(), out var currency)
            ? currency
            : throw new NopException($"The {code} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the SDK country of an ISO 3166 two-letter code
    /// </summary>
    /// <param name="code">Country code</param>
    /// <returns>The country; null when the code is empty or the SDK has no such country</returns>
    public static Country ToCountry(string code)
    {
        return !string.IsNullOrEmpty(code) && Country.TryGetKnownValue(code.ToUpperInvariant(), out var country) ? country : null;
    }
}
