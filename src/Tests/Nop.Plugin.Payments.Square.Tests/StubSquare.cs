using System.Net;
using System.Text;
using System.Text.Json;
using Nop.Plugin.Payments.Square.Services;
using Square;
using Square.Core.Configuration;
using Square.Servers;

namespace Nop.Plugin.Payments.Square.Tests;

/// <summary>
/// Answers Square calls with canned SDK response objects and remembers the request bodies
/// </summary>
public class StubSquare : HttpMessageHandler, ISquareClientFactory
{
    private readonly Dictionary<string, (HttpStatusCode Status, object Body)> _responses = new();

    public Dictionary<string, string> RequestBodies { get; } = new();

    /// <summary>
    /// Every call made, as "METHOD /path?query", in order
    /// </summary>
    public List<string> Calls { get; } = new();

    /// <summary>
    /// Sets the response of a call, e.g. Respond("GET /v2/customers/C1", new RetrieveCustomerResponse { ... })
    /// </summary>
    public StubSquare Respond(string call, object body, HttpStatusCode status = HttpStatusCode.OK)
    {
        _responses[call] = (status, body);
        return this;
    }

    public T RequestBody<T>(string call) => JsonSerializer.Deserialize<T>(RequestBodies[call]);

    public Task<SquareClient> CreateAsync(int storeId) => Task.FromResult(new SquareClient(new HttpClient(this, false), new SquareClientOptions
    {
        BearerAuth = "test",
        Environment = ServerEnvironment.Production,
        Retry = RetryOptions.Disabled()
    }));

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var call = $"{request.Method} {request.RequestUri!.AbsolutePath}";
        Calls.Add($"{request.Method} {request.RequestUri.PathAndQuery}");
        if (request.Content != null)
            RequestBodies[call] = await request.Content.ReadAsStringAsync(cancellationToken);

        //a response set for query parameters (e.g. "GET /v2/cards?cursor=P2", a later page) wins over the one set for the path
        var query = request.RequestUri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);
        var byQuery = _responses
            .Where(entry => entry.Key.StartsWith(call + "?", StringComparison.Ordinal)
                && entry.Key[(call.Length + 1)..].Split('&').All(query.Contains))
            .Select(entry => (Found: true, entry.Value))
            .FirstOrDefault();

        var response = byQuery.Value;
        if (!byQuery.Found && !_responses.TryGetValue(call, out response))
            return new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };

        return new HttpResponseMessage(response.Status)
        {
            Content = new StringContent(JsonSerializer.Serialize(response.Body), Encoding.UTF8, "application/json")
        };
    }
}
