using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.API.Middleware;

/// <summary>
/// Global exception handling: app mein kahin bhi unexpected error (exception) aaye,
/// to app crash nahi hoti. Ye class:
///   1. Error ko Serilog se log karti hai (file + console), traceId ke saath
///   2. User ko ek saaf JSON message (ProblemDetails format) bhejti hai
///   3. Production mein andar ki technical details chhupa leti hai
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        var traceId = httpContext.TraceIdentifier;

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception,
                "Unhandled exception on {Method} {Path}. TraceId: {TraceId}",
                httpContext.Request.Method, httpContext.Request.Path, traceId);
        }
        else
        {
            _logger.LogWarning("Handled {ExceptionType} on {Method} {Path}: {Message}. TraceId: {TraceId}",
                exception.GetType().Name, httpContext.Request.Method, httpContext.Request.Path, exception.Message, traceId);
        }

        // 500 errors mein production par technical message nahi dikhate (security)
        var detail = statusCode == StatusCodes.Status500InternalServerError && !_environment.IsDevelopment()
            ? "Something went wrong on our side. Please try again later."
            : exception.Message;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problem.Extensions["traceId"] = traceId;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true; // "error handle ho gaya", aage mat bhejo
    }
}
