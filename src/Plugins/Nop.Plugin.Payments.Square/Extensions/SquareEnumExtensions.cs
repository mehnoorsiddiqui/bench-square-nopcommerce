using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

public static class SquareEnumExtensions
{
    public static Currency ToCurrency(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        if (Currency.TryGetKnownValue(value, out var currency))
            return currency;

        throw new NopException($"The {value} currency is not supported by Square");
    }

    public static Country ToCountry(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        return Country.TryGetKnownValue(value, out var country) ? country : null;
    }
}
