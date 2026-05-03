using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Common.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException exception)
        {
            _logger.LogWarning(exception, "Application error while processing {Path}", context.Request.Path);
            await WriteErrorResponseAsync(context, StatusCodes.Status500InternalServerError, exception.Message);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled error while processing {Path}", context.Request.Path);
            await WriteErrorResponseAsync(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        if (IsHtmlRequest(context))
        {
            context.Items["ErrorMessage"] = message;
            context.Response.Redirect("/Home/Error");
            return;
        }

        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { message, traceId = context.TraceIdentifier });
    }

    private static bool IsHtmlRequest(HttpContext context)
    {
        if (context.Request.Headers.Accept.Count == 0)
        {
            return true;
        }

        return context.Request.Headers.Accept.Any(value => value?.Contains("text/html", StringComparison.OrdinalIgnoreCase) == true);
    }
}
