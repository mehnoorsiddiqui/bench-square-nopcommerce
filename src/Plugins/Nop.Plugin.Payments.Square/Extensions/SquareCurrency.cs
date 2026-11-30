using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

public static class SquareCurrency
{
    /// <summary>
    /// Gets the Square currency for an ISO 4217 code
    /// </summary>
    /// <param name="code">Currency code, e.g. "USD"</param>
    /// <returns>The Square currency; null when the code is empty</returns>
    /// <exception cref="NopException">The code is not a currency Square declares</exception>
    public static global::Square.Models.Enums.Currency FromCode(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        return global::Square.Models.Enums.Currency.GetKnownValues()
            .FirstOrDefault(currency => string.Equals(currency.Value, code, StringComparison.OrdinalIgnoreCase))
            ?? throw new NopException($"The {code} currency is not supported by the Square");
    }
}
