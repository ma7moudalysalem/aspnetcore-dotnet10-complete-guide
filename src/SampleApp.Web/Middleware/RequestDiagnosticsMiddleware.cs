using System.Diagnostics;
using DotNet10.SampleApp.Web.Services;

namespace DotNet10.SampleApp.Web.Middleware;

public sealed class RequestDiagnosticsMiddleware
{
    private const string HeaderName = "X-Correlation-ID";
    private readonly RequestDelegate _next;

    public RequestDiagnosticsMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, DiagnosticsStore diagnosticsStore, ILogger<RequestDiagnosticsMiddleware> logger)
    {
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N");
        }

        context.Items[HeaderName] = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (logger.BeginScope(new Dictionary<string, object?> { ["CorrelationId"] = correlationId }))
        {
            await _next(context);
        }

        diagnosticsStore.Record(
            "HTTP",
            $"{context.Request.Method} {context.Request.Path} -> {context.Response.StatusCode} ({correlationId})");
    }
}
