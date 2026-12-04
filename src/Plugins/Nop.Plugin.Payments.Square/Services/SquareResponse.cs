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
    /// Resolves a currency code to the SDK's currency enum; null when the SDK does not know the code
    /// </summary>
    /// <param name="currencyCode">ISO 4217 currency code</param>
    public static Currency ToCurrency(string currencyCode)
    {
        return Currency.TryGetKnownValue(currencyCode, out var currency) ? currency : null;
    }

    /// <summary>
    /// Resolves a two-letter country code to the SDK's country enum; null when the SDK does not know the code
    /// </summary>
    /// <param name="countryCode">ISO 3166-1-alpha-2 country code</param>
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
