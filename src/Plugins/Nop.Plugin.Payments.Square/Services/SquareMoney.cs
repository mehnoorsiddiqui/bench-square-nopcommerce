using Nop.Core;
using Square.Models;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Helpers for building Square amounts of money
/// </summary>
public static class SquareMoney
{
    /// <summary>
    /// Gets the Square currency for an ISO 4217 currency code
    /// </summary>
    /// <param name="currencyCode">Currency code, e.g. "USD"</param>
    /// <returns>The Square currency</returns>
    /// <exception cref="NopException">Square does not know the currency</exception>
    public static Currency ToCurrency(string currencyCode)
    {
        //Square's currency codes are upper case; an undeclared code cannot be sent
        if (string.IsNullOrEmpty(currencyCode)
            || !Currency.TryGetKnownValue(currencyCode.ToUpperInvariant(), out var currency)
            || currency is null)
        {
            throw new NopException($"The {currencyCode} currency is not supported by the Square");
        }

        return currency;
    }

    /// <summary>
    /// Creates an amount of money
    /// </summary>
    /// <param name="amount">Amount in the smallest currency unit</param>
    /// <param name="currencyCode">Currency code, e.g. "USD"</param>
    /// <returns>The amount of money</returns>
    /// <exception cref="NopException">Square does not know the currency</exception>
    public static Money Create(long amount, string currencyCode)
    {
        return new Money { Amount = amount, Currency = ToCurrency(currencyCode) };
    }
}
