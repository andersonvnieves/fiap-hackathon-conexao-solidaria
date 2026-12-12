using System.Diagnostics;
using System.Security.Claims;
using Microsoft.Extensions.Primitives;

namespace br.com.conexao_solidaria.UsuarioService.WebAPI.Middlewares;

public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    public const string CorrelationHeaderName = "X-Correlation-ID";
    public const string CorrelationItemName = "CorrelationId";

    public async Task InvokeAsync(HttpContext context)
    {
        var startTimestamp = Stopwatch.GetTimestamp();
        var correlationId = GetOrCreateCorrelationId(context);

        context.Items[CorrelationItemName] = correlationId;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[CorrelationHeaderName] = correlationId;
            return Task.CompletedTask;
        });

        var method = context.Request.Method;
        var path = context.Request.Path;
        var queryString = context.Request.QueryString.Value;
        var traceId = context.TraceIdentifier;
        var remoteIp = context.Connection.RemoteIpAddress?.ToString();
        var userAgent = context.Request.Headers.UserAgent.ToString();
        var contentType = context.Request.ContentType;
        var contentLength = context.Request.ContentLength;

        using var scope = logger.BeginScope(new Dictionary<string, object?>
        {
            ["CorrelationId"] = correlationId,
            ["TraceId"] = traceId
        });

        logger.LogInformation(
            "HTTP {Method} {Path}{QueryString} started. RemoteIp={RemoteIp}, UserAgent={UserAgent}, ContentType={ContentType}, ContentLength={ContentLength}",
            method,
            path,
            queryString,
            remoteIp,
            userAgent,
            contentType,
            contentLength);

        try
        {
            await next(context);
        }
        finally
        {
            var elapsedMs = (long)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;
            var statusCode = context.Response.StatusCode;
            var responseContentType = context.Response.ContentType;
            var userId =
                context.User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                context.User.Identity?.Name;

            var level = statusCode >= 500 ? LogLevel.Error :
                statusCode >= 400 ? LogLevel.Warning :
                LogLevel.Information;

            logger.Log(
                level,
                "HTTP {Method} {Path}{QueryString} finished. StatusCode={StatusCode}, ElapsedMs={ElapsedMs}, UserId={UserId}, ResponseContentType={ResponseContentType}",
                method,
                path,
                queryString,
                statusCode,
                elapsedMs,
                userId,
                responseContentType);
        }
    }

    private static string GetOrCreateCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(CorrelationHeaderName, out StringValues values))
        {
            var candidate = values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
            if (!string.IsNullOrWhiteSpace(candidate))
                return candidate.Trim();
        }

        return Guid.NewGuid().ToString();
    }
}

public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLoggingMiddleware(this IApplicationBuilder builder)
        => builder.UseMiddleware<RequestLoggingMiddleware>();
}
