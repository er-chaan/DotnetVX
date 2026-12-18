using DotnetVX.Api.Core.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DotnetVX.Api.Infrastructure.Http;

/// <summary>
/// Translates domain/application exceptions and unhandled faults into RFC 9457 ProblemDetails.
/// </summary>
public sealed partial class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception on {Method} {Path}")]
    private static partial void LogUnhandledException(ILogger logger, string method, string path, Exception exception);

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = httpContext.TraceIdentifier;
        var correlationId = httpContext.Items[CorrelationIdMiddleware.HeaderName]?.ToString();
        if (correlationId is not null)
        {
            httpContext.Response.Headers[CorrelationIdMiddleware.HeaderName] = correlationId;
        }

        if (exception is DomainValidationException validationEx)
        {
            var validationProblem = new HttpValidationProblemDetails(validationEx.Errors)
            {
                Status = validationEx.StatusCode,
                Title = validationEx.Title,
                Detail = validationEx.Message,
                Instance = httpContext.Request.Path,
            };
            validationProblem.Extensions["traceId"] = traceId;
            if (correlationId is not null) validationProblem.Extensions["correlationId"] = correlationId;

            httpContext.Response.StatusCode = validationEx.StatusCode;
            await httpContext.Response.WriteAsJsonAsync(validationProblem, cancellationToken);
            return true;
        }

        if (exception is AppException appEx)
        {
            var problem = new ProblemDetails
            {
                Status = appEx.StatusCode,
                Title = appEx.Title,
                Detail = appEx.Message,
                Instance = httpContext.Request.Path,
            };
            problem.Extensions["traceId"] = traceId;
            if (correlationId is not null) problem.Extensions["correlationId"] = correlationId;

            httpContext.Response.StatusCode = appEx.StatusCode;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }

        LogUnhandledException(logger, httpContext.Request.Method, httpContext.Request.Path, exception);

        var serverProblem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Internal Server Error",
            Detail = "An unexpected error occurred.",
            Instance = httpContext.Request.Path,
        };
        serverProblem.Extensions["traceId"] = traceId;
        if (correlationId is not null) serverProblem.Extensions["correlationId"] = correlationId;

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(serverProblem, cancellationToken);
        return true;
    }
}
