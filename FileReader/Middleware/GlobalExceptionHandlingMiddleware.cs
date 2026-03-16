using System.Net;
using System.Text.Json;
using FileReader.Models;
using FileReader.Options;
using Microsoft.Extensions.Options;

namespace FileReader.Middleware;

public sealed class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;
    private readonly ErrorHandlingOptions _options;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger,
        IOptions<ErrorHandlingOptions> options)
    {
        _next    = next            ?? throw new ArgumentNullException(nameof(next));
        _logger  = logger          ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value  ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Request cancelled by client. TraceId={TraceId} RequestPath={RequestPath}",
                context.TraceIdentifier, context.Request.Path);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(
                exception,
                "Exception occurred after response had already started. TraceId={TraceId}",
                context.TraceIdentifier);
            return;
        }

        var traceId = context.TraceIdentifier;

        var (statusCode, message) = MapException(exception);

        _logger.LogError(
            exception,
            "Unhandled exception caught by middleware. TraceId={TraceId} RequestPath={RequestPath} Method={Method} StatusCode={StatusCode}",
            traceId, context.Request.Path, context.Request.Method, (int)statusCode);

        var response = new ErrorResponse
        {
            StatusCode = (int)statusCode,
            Message    = message,
            Details    = _options.ShowExceptionDetails ? exception.Message : null,
            TraceId    = traceId
        };

        context.Response.StatusCode  = (int)statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, SerializerOptions));
    }

    private static (HttpStatusCode StatusCode, string Message) MapException(Exception exception) =>
        exception switch
        {
            FileNotFoundException => (HttpStatusCode.NotFound,            "The requested data file was not found."),
            ArgumentException     => (HttpStatusCode.BadRequest,          "A bad request argument was provided."),
            _                     => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };
}
