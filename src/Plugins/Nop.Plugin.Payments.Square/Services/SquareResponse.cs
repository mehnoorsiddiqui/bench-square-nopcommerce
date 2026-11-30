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
    /// Converts a currency code to the SDK's currency value
    /// </summary>
    /// <param name="currencyCode">Currency code, in ISO 4217 format</param>
    /// <returns>The currency value; null when no code is given</returns>
    public static Currency ToCurrency(string currencyCode)
    {
        if (string.IsNullOrEmpty(currencyCode))
            return null;

        return Currency.TryGetKnownValue(currencyCode, out var currency) ? currency : Currency.UnknownCurrency;
    }

    /// <summary>
    /// Converts a country code to the SDK's country value
    /// </summary>
    /// <param name="countryCode">Country code, in ISO 3166-1-alpha-2 format</param>
    /// <returns>The country value; null when no code is given</returns>
    public static Country ToCountry(string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode))
            return null;

        return Country.TryGetKnownValue(countryCode, out var country) ? country : Country.Zz;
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
