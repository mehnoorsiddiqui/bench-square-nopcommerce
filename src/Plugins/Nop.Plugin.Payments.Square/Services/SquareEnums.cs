using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts store values to the Square SDK's enums, which cannot be built from an undeclared value
/// </summary>
public static class SquareEnums
{
    /// <summary>
    /// Gets the Square currency of a currency code
    /// </summary>
    /// <param name="code">ISO 4217 currency code</param>
    /// <returns>Square currency</returns>
    public static Currency ToCurrency(string code)
    {
        if (Currency.TryGetKnownValue(code, out var currency) && currency is not null)
            return currency;

        throw new NopException($"Square does not support the currency '{code}'");
    }

    /// <summary>
    /// Gets the Square country of a two-letter ISO code
    /// </summary>
    /// <param name="code">ISO 3166-1 alpha-2 country code</param>
    /// <returns>Square country; null when Square does not declare the country, so that the address is sent without it</returns>
    public static Country ToCountry(string code)
    {
        return Country.TryGetKnownValue(code, out var country) ? country : null;
    }
}
