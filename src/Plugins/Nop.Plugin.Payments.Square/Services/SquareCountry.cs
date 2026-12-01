using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Converts ISO 3166-1 alpha-2 country codes to the Square SDK country type
/// </summary>
public static class SquareCountry
{
    /// <summary>
    /// Gets the Square country for the ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="countryCode">ISO 3166-1 alpha-2 country code</param>
    /// <returns>The Square country; null when the SDK does not declare the code</returns>
    public static Country ToSquareCountry(string countryCode)
    {
        return !string.IsNullOrEmpty(countryCode) && Country.TryGetKnownValue(countryCode.ToUpperInvariant(), out var country)
            ? country
            : null;
    }
}
