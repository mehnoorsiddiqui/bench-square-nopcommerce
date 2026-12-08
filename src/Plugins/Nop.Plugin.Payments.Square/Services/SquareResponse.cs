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
    /// Gets the SDK currency of an ISO currency code
    /// </summary>
    /// <param name="code">ISO 4217 currency code</param>
    /// <returns>The SDK currency</returns>
    /// <exception cref="NopException">The currency is not one Square declares</exception>
    public static Currency ToCurrency(string code)
    {
        return Currency.TryGetKnownValue(code, out var currency) && currency != null
            ? currency
            : throw new NopException($"The {code} currency is not supported by the Square");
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
