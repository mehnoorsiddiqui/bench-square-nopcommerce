namespace Nop.Plugin.Payments.Square.Extensions;

public static class SquareCountry
{
    /// <summary>
    /// Gets the Square country for an ISO 3166-1 alpha-2 code
    /// </summary>
    /// <param name="code">Country code, e.g. "US"</param>
    /// <returns>The Square country; null when the code is empty or not a country Square declares</returns>
    public static global::Square.Models.Enums.Country FromCode(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        return global::Square.Models.Enums.Country.GetKnownValues()
            .FirstOrDefault(country => string.Equals(country.Value, code, StringComparison.OrdinalIgnoreCase));
    }
}
