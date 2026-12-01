using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

internal static class SquareEnumExtensions
{
    public static Currency ToSquareCurrency(this string code) =>
        Currency.TryGetKnownValue(code, out var currency) ? currency : null;

    public static Country ToSquareCountry(this string code) =>
        Country.TryGetKnownValue(code, out var country) ? country : null;
}
