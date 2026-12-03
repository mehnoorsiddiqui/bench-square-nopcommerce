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
    /// Converts an ISO 4217 currency code to Square's currency value
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    /// <returns>Square currency value</returns>
    /// <exception cref="NopException">The code is not a currency Square declares</exception>
    public static Currency ToCurrency(string currencyCode)
    {
        if (Currency.TryGetKnownValue(currencyCode, out var currency))
            return currency;

        throw new NopException($"The {currencyCode} currency is not supported by Square");
    }

    /// <summary>
    /// Converts an ISO 3166-1 alpha-2 country code to Square's country value
    /// </summary>
    /// <param name="countryCode">ISO 3166-1 alpha-2 country code</param>
    /// <returns>Square country value; null when Square does not declare the code</returns>
    public static Country ToCountry(string countryCode)
    {
        return Country.TryGetKnownValue(countryCode, out var country) ? country : null;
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
