using Nop.Core;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Extensions;

public static class SquareCurrencyExtensions
{
    #region Methods

    /// <summary>
    /// Converts an ISO 4217 currency code to the Square currency
    /// </summary>
    /// <remarks>
    /// Square money amounts carry a typed currency; a code Square does not declare cannot be sent at all,
    /// so it is reported the same way as any other currency Square does not support.
    /// </remarks>
    /// <param name="currencyCode">Currency code (e.g. "USD")</param>
    /// <returns>The Square currency</returns>
    /// <exception cref="NopException">The currency is not supported by Square</exception>
    public static Currency ToSquareCurrency(this string currencyCode)
    {
        if (!Currency.TryGetKnownValue(currencyCode?.Trim().ToUpperInvariant(), out var currency) || currency == null)
            throw new NopException($"The {currencyCode} currency is not supported by the Square");

        return currency;
    }

    #endregion
}
