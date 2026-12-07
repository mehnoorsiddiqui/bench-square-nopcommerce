using Nop.Core;
using Square.Models;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Builds Square money amounts
/// </summary>
public static class SquareMoney
{
    /// <summary>
    /// Creates a Square money amount
    /// </summary>
    /// <param name="amount">Amount in the smallest currency unit</param>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>The money amount</returns>
    /// <exception cref="NopException">Square does not know the currency</exception>
    public static Money Create(long amount, string currencyCode)
    {
        if (!Currency.TryGetKnownValue(currencyCode?.ToUpperInvariant(), out var currency) || currency is null)
            throw new NopException($"The {currencyCode} currency is not supported by the Square");

        return new Money { Amount = amount, Currency = currency };
    }
}
