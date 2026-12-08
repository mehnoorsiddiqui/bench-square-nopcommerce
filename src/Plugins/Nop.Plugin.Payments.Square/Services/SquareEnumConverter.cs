using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Maps raw ISO codes to the SDK's type-safe enums
/// </summary>
internal static class SquareEnumConverter
{
    /// <summary>
    /// Maps an ISO 4217 currency code to a Square currency; null for an empty code
    /// </summary>
    public static Currency ToCurrency(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        return Currency.TryGetKnownValue(code, out var currency) ? currency : Currency.UnknownCurrency;
    }

    /// <summary>
    /// Maps an ISO 3166-1 alpha-2 country code to a Square country; null for an empty code
    /// </summary>
    public static Country ToCountry(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        return Country.TryGetKnownValue(code, out var country) ? country : Country.Zz;
    }
}
