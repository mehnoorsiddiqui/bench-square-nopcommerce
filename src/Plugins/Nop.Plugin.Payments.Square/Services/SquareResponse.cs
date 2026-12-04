using Nop.Core;
using Square.Models;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Helpers for reading Square responses
/// </summary>
public static class SquareResponse
{
    /// <summary>
    /// Converts a currency code to the Square currency type
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>The Square currency; null when no code is supplied</returns>
    public static Currency ParseCurrency(string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Converts an ISO 3166-1-alpha-2 country code to the Square country type
    /// </summary>
    /// <param name="countryCode">ISO 3166-1-alpha-2 country code</param>
    /// <returns>The Square country; null when no code is supplied</returns>
    public static Country ParseCountry(string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        if (Country.TryGetKnownValue(countryCode, out var country))
            return country;

        throw new NopException($"The {countryCode} country is not supported by the Square");
    }

    /// <summary>
    /// Throws when a Square response carries errors
    /// </summary>
    /// <param name="errors">The "errors" member of the response</param>
    public static void ThrowIfErrors(IReadOnlyList<Error> errors)
    {
        if (!(errors?.Any() ?? false))
            return;

        var errorsMessage = string.Join(";", errors.Select(error => error.Detail));

        throw new NopException($"There are errors in the service response. {errorsMessage}");
    }
}
