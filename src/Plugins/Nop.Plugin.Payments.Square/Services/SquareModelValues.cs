using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts the raw codes the plugin keeps in its settings to the SDK's typed enum values
/// </summary>
internal static class SquareModelValues
{
    /// <summary>
    /// Resolves a currency code to the SDK's currency value; null when the SDK does not know it
    /// </summary>
    public static Currency ToCurrency(string code) =>
        Currency.TryGetKnownValue(code, out var currency) ? currency : null;

    /// <summary>
    /// Resolves a two-letter ISO country code to the SDK's country value; null when the SDK does not know it
    /// </summary>
    public static Country ToCountry(string code) =>
        Country.TryGetKnownValue(code, out var country) ? country : null;
}
