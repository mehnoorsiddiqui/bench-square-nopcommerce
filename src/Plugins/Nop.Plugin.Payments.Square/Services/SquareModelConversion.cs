using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts the string values the plugin keeps to the typed values the Square models declare
/// </summary>
internal static class SquareModelConversion
{
    /// <summary>
    /// Converts a currency code to the Square currency value
    /// </summary>
    /// <param name="value">Currency code</param>
    /// <returns>Square currency value</returns>
    public static Currency ToCurrency(string value)
    {
        if (Currency.TryGetKnownValue(value, out var currency))
            return currency;

        throw new NopException($"The {value} currency is not supported by Square");
    }

    /// <summary>
    /// Converts a two-letter country code to the Square country value
    /// </summary>
    /// <param name="value">Two-letter country code</param>
    /// <returns>Square country value</returns>
    public static Country ToCountry(string value)
    {
        if (Country.TryGetKnownValue(value, out var country))
            return country;

        throw new NopException($"The {value} country is not supported by Square");
    }
}
