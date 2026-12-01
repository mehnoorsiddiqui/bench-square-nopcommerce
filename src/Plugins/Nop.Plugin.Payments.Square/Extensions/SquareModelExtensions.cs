using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

public static class SquareModelExtensions
{
    #region Methods

    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        return Currency.TryGetKnownValue(currencyCode.ToUpperInvariant(), out currency) ? currency : null;
    }

    public static Country ToSquareCountry(this string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        if (Country.TryGetKnownValue(countryCode, out var country))
            return country;

        return Country.TryGetKnownValue(countryCode.ToUpperInvariant(), out country) ? country : null;
    }

    #endregion
}
