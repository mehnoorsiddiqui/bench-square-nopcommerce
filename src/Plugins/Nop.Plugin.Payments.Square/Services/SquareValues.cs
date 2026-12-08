using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts plain values to the SDK's enum types (which have no public factory)
/// </summary>
public static class SquareValues
{
    /// <summary>
    /// Gets the SDK currency for an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The currency; null when the code is empty</returns>
    /// <exception cref="NopException">Square does not know the currency</exception>
    public static Currency GetCurrency(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        return Currency.TryGetKnownValue(code, out var currency) && currency != null
            ? currency
            : throw new NopException($"The {code} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the SDK country for an ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="code">Country code</param>
    /// <returns>The country; null when the code is empty or Square does not know it</returns>
    public static Country GetCountry(string code)
    {
        return Country.TryGetKnownValue(code, out var country) ? country : null;
    }
}
