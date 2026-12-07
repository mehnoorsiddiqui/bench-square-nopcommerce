using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts the codes nopCommerce works with into the SDK's typed enums
/// </summary>
public static class SquareEnums
{
    /// <summary>
    /// Gets the Square currency of an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The currency; null when the code is empty</returns>
    /// <exception cref="NopException">The code is not a currency Square declares</exception>
    public static Currency ToCurrency(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        return Currency.TryGetKnownValue(code.ToUpperInvariant(), out var currency)
            ? currency
            : throw new NopException($"The {code} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="code">Country code</param>
    /// <returns>The country; null when the code is empty or not a country Square declares</returns>
    public static Country ToCountry(string code)
    {
        return !string.IsNullOrEmpty(code) && Country.TryGetKnownValue(code.ToUpperInvariant(), out var country) ? country : null;
    }
}
