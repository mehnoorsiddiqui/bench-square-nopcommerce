using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts plain codes to the SDK's type-safe enum values
/// </summary>
internal static class SquareModelConverter
{
    /// <summary>
    /// Converts an ISO 4217 currency code to the Square currency
    /// </summary>
    /// <param name="currencyCode">Currency code</param>
    /// <returns>The Square currency</returns>
    public static Currency ToCurrency(string currencyCode)
    {
        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Converts an ISO 3166 country code to the Square country; null when the code is not known
    /// </summary>
    /// <param name="countryCode">Country code</param>
    /// <returns>The Square country</returns>
    public static Country ToCountry(string countryCode)
    {
        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
    }
}
