using System.Text.RegularExpressions;

namespace QuoteHub.Api.Middlewares;

public sealed partial class CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
{
    public const string HeaderName = "X-Correlation-ID";

    private const string _itemKey = "CorrelationId";

    private readonly RequestDelegate _next = next;
    private readonly ILogger<CorrelationIdMiddleware> _logger = logger;

    public static string? Get(HttpContext context) => context.Items[_itemKey] as string;

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var header) && SafeId().IsMatch(header.ToString())
            ? header.ToString()
            : Guid.NewGuid().ToString();

        context.Items[_itemKey] = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (_logger.BeginScope(new Dictionary<string, object> { [_itemKey] = correlationId }))
        {
            await _next(context);
        }
    }

    // Caller-supplied ids end up in logs: anything outside this shape is replaced to prevent log forging.
    [GeneratedRegex("^[A-Za-z0-9._-]{1,64}$")]
    private static partial Regex SafeId();
}
