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

    /// <summary>
    /// Converts a currency code to the SDK currency value
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>The currency value; null when no code is given</returns>
    public static Currency ToCurrency(string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by the Square");
    }

    /// <summary>
    /// Converts a country code to the SDK country value
    /// </summary>
    /// <param name="countryCode">ISO 3166-1-alpha-2 country code</param>
    /// <returns>The country value; null when the code is not one the SDK declares</returns>
    public static Country ToCountry(string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
    }
}
