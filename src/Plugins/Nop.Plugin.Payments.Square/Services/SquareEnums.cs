using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Resolves raw codes to the SDK's enum types (an enum has no public factory for a value it does not declare)
/// </summary>
public static class SquareEnums
{
    /// <summary>
    /// Gets the Square currency of an ISO 4217 code
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>The Square currency</returns>
    /// <exception cref="NopException">Square does not support the currency</exception>
    public static Currency ToCurrency(string currencyCode)
    {
        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="twoLetterIsoCode">Country code</param>
    /// <returns>The Square country; null when Square does not declare it</returns>
    public static Country? ToCountry(string twoLetterIsoCode)
    {
        return Country.TryGetKnownValue(twoLetterIsoCode, out var country) ? country : null;
    }
}
