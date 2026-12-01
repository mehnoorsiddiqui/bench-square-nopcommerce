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
    /// Converts an ISO 4217 currency code to the currency Square's models hold
    /// </summary>
    /// <param name="code">Currency code</param>
    /// <returns>The currency; null when no code is given</returns>
    public static Currency ToCurrency(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        //an undeclared value cannot be built from the SDK's open enum, so it cannot be sent
        if (!Currency.TryGetKnownValue(code, out var currency))
            throw new NopException($"The currency '{code}' is not supported by the Square SDK");

        return currency;
    }
}
