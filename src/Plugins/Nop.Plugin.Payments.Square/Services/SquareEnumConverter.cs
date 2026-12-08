using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Maps plain codes (ISO currency and country codes) onto the SDK's enum types, which have no public factory
/// </summary>
public static class SquareEnumConverter
{
    /// <summary>
    /// Gets the Square currency of an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The Square currency; null when the code is empty</returns>
    /// <exception cref="NopException">The code is not a currency Square declares</exception>
    public static Currency ToCurrency(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        return Currency.TryGetKnownValue(code, out var currency)
            ? currency
            : throw new NopException($"The {code} currency is not supported by the Square");
    }

    /// <summary>
    /// Gets the Square country of an ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="code">Country code</param>
    /// <returns>The Square country; null when the code is empty or not a country Square declares</returns>
    public static Country ToCountry(string code)
    {
        return Country.TryGetKnownValue(code, out var country) ? country : null;
    }
}
