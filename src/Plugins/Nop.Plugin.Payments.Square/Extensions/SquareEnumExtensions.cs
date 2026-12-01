using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

/// <summary>
/// Resolves the plain codes nopCommerce works with into the SDK's enums, which cannot be constructed from an arbitrary value
/// </summary>
public static class SquareEnumExtensions
{
    #region Methods

    /// <summary>
    /// Resolves an ISO 4217 currency code
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The Square currency; null when the code is empty or Square does not declare it</returns>
    public static Currency ToSquareCurrency(string code)
    {
        return Currency.TryGetKnownValue(code?.ToUpperInvariant(), out var currency) ? currency : null;
    }

    /// <summary>
    /// Resolves an ISO 3166-1 alpha-2 country code
    /// </summary>
    /// <param name="code">Country code</param>
    /// <returns>The Square country; null when the code is empty or Square does not declare it</returns>
    public static Country ToSquareCountry(string code)
    {
        return Country.TryGetKnownValue(code?.ToUpperInvariant(), out var country) ? country : null;
    }

    #endregion
}
