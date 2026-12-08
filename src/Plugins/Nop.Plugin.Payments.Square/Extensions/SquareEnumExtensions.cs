using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

internal static class SquareEnumExtensions
{
    public static Currency ToSquareCurrency(this string value) =>
        Currency.TryGetKnownValue(value, out var currency) ? currency : null;

    public static Country ToSquareCountry(this string value) =>
        Country.TryGetKnownValue(value, out var country) ? country : null;
}
