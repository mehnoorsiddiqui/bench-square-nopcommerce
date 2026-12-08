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
    private readonly Dictionary<string, Queue<(HttpStatusCode Status, object Body)>> _pages = new();

    public Dictionary<string, string> RequestBodies { get; } = new();

    /// <summary>
    /// Sets the response of a call, e.g. Respond("GET /v2/customers/C1", new RetrieveCustomerResponse { ... })
    /// </summary>
    public StubSquare Respond(string call, object body, HttpStatusCode status = HttpStatusCode.OK)
    {
        _responses[call] = (status, body);
        return this;
    }

    /// <summary>
    /// Queues one response per call in order (e.g. the pages of a list); the last one keeps answering
    /// </summary>
    public StubSquare RespondInOrder(string call, params object[] bodies)
    {
        _pages[call] = new Queue<(HttpStatusCode, object)>(bodies.Select(body => (HttpStatusCode.OK, body)));
        return this;
    }

    /// <summary>
    /// Every call made, in order, with its query string
    /// </summary>
    public List<string> Calls { get; } = new();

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
        Calls.Add($"{call}{request.RequestUri.Query}");
        if (request.Content != null)
            RequestBodies[call] = await request.Content.ReadAsStringAsync(cancellationToken);

        if (_pages.TryGetValue(call, out var pages) && pages.Count > 0)
            _responses[call] = pages.Count > 1 ? pages.Dequeue() : pages.Peek();

        if (!_responses.TryGetValue(call, out var response))
            return new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };

        return new HttpResponseMessage(response.Status)
        {
            Content = new StringContent(JsonSerializer.Serialize(response.Body), Encoding.UTF8, "application/json")
        };
    }
}
