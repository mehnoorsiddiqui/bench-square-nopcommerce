using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts nopCommerce codes into the SDK's enum types, which are declared sets of values
/// </summary>
public static class SquareValues
{
    /// <summary>
    /// Gets the SDK currency of an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The SDK currency</returns>
    /// <exception cref="NopException">The currency is not one the Square SDK declares</exception>
    public static Currency ToCurrency(string code)
    {
        return Currency.TryGetKnownValue(code?.ToUpperInvariant(), out var currency)
            ? currency
            : throw new NopException($"The {code} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the SDK country of an ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="code">Two-letter country code</param>
    /// <returns>The SDK country; null when the SDK does not declare it</returns>
    public static Country? ToCountry(string code)
    {
        return Country.TryGetKnownValue(code?.ToUpperInvariant(), out var country) ? country : null;
    }
}
