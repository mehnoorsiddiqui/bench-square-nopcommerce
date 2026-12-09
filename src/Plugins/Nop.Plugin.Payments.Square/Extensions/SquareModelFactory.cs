using Square.Core.Models;
using Square.Models;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

internal static class SquareModelFactory
{
    public static Money CreateMoney(long amount, string currencyCode)
    {
        var money = new Money { Amount = amount };
        if (string.IsNullOrEmpty(currencyCode))
            return money;

        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return money with { Currency = currency };

        var additionalProperties = new AdditionalProperties();
        additionalProperties.Set("currency", currencyCode);

        return money with { AdditionalProperties = additionalProperties };
    }
}
