using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;

namespace br.com.conexao_solidaria.CampanhaService.WebAPI.Middlewares;

public sealed class ErrorHandlingMiddleware(
    RequestDelegate next,
    ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation(
                "Request cancelled by client for HTTP {Method} {Path}{QueryString}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString.Value);

            if (!context.Response.HasStarted)
                context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
        }
        catch (Exception ex)
        {
            var correlationId =
                context.Items.TryGetValue(RequestLoggingMiddleware.CorrelationItemName, out var fromItems) ? fromItems?.ToString() :
                context.Request.Headers.TryGetValue(RequestLoggingMiddleware.CorrelationHeaderName, out var fromHeader) ? fromHeader.ToString() :
                context.TraceIdentifier;

            var userId =
                context.User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
                context.User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                context.User.Identity?.Name;

            using var scope = logger.BeginScope(new Dictionary<string, object?>
            {
                ["CorrelationId"] = correlationId,
                ["TraceId"] = context.TraceIdentifier
            });

            logger.LogError(
                ex,
                "Unhandled exception while processing HTTP {Method} {Path}{QueryString}. UserId={UserId}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString.Value,
                userId);

            await HandleExceptionAsync(context, ex, correlationId);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception,
        string? correlationId)
    {
        if (context.Response.HasStarted)
            throw exception;

        var (statusCode, payload) = exception switch
        {
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                new
                {
                    message = "Unauthorized",
                    status = StatusCodes.Status401Unauthorized,
                    correlationId
                }),

            _ => (
                HttpStatusCode.InternalServerError,
                new
                {
                    message = "Unexpected error",
                    status = StatusCodes.Status500InternalServerError,
                    correlationId
                })
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        await JsonSerializer.SerializeAsync(
            context.Response.Body,
            payload,
            cancellationToken: context.RequestAborted);
    }
}

public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseErrorHandlingMiddleware(this IApplicationBuilder builder)
        => builder.UseMiddleware<ErrorHandlingMiddleware>();
}