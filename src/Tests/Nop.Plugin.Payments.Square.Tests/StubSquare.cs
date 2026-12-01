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
    /// The query string of the last request of each call (keyed like the responses, without the query)
    /// </summary>
    public Dictionary<string, string> RequestQueries { get; } = new();

    /// <summary>
    /// Sets the response of a call, e.g. Respond("GET /v2/customers/C1", new RetrieveCustomerResponse { ... }).
    /// A call may name query parameters ("GET /v2/cards?cursor=page2"); it then answers only requests carrying them,
    /// and takes precedence over the call without them.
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
        var query = request.RequestUri.Query.TrimStart('?');
        RequestQueries[call] = query;
        if (request.Content != null)
            RequestBodies[call] = await request.Content.ReadAsStringAsync(cancellationToken);

        var parameters = query.Split('&', StringSplitOptions.RemoveEmptyEntries);
        var key = _responses.Keys
            .Where(key => key == call || (key.StartsWith(call + "?", StringComparison.Ordinal)
                && key[(call.Length + 1)..].Split('&').All(parameters.Contains)))
            .OrderByDescending(key => key.Length)
            .FirstOrDefault();

        if (key == null || !_responses.TryGetValue(key, out var response))
            return new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };

        return new HttpResponseMessage(response.Status)
        {
            Content = new StringContent(JsonSerializer.Serialize(response.Body), Encoding.UTF8, "application/json")
        };
    }
}
