using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Resolves the SDK's typed enums from the raw ISO codes the plugin holds
/// </summary>
internal static class SquareEnumConverter
{
    /// <summary>
    /// Resolves a currency code to the SDK enum
    /// </summary>
    /// <param name="value">ISO 4217 currency code</param>
    /// <returns>The currency; null when the code is empty</returns>
    public static Currency? ToCurrency(string value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        return Currency.TryGetKnownValue(value, out var currency)
            ? currency
            : throw new NopException($"The {value} currency is not supported by the Square");
    }

    /// <summary>
    /// Resolves a two-letter country code to the SDK enum
    /// </summary>
    /// <param name="value">ISO 3166-1 alpha-2 country code</param>
    /// <returns>The country; null when the code is empty or not known</returns>
    public static Country? ToCountry(string value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        return Country.TryGetKnownValue(value, out var country) ? country : null;
    }
}
