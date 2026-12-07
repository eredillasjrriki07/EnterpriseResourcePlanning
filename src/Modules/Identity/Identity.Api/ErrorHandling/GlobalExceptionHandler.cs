using ERP.SharedKernel.Primitives;
using Identity.Api.Web;
using Identity.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Identity.Api.ErrorHandling;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
    {
        // The client closed the connection before we answered. That is not an error.
        if (exception is OperationCanceledException && http.RequestAborted.IsCancellationRequested)
        {
            logger.LogDebug("Request aborted by the client: {Method} {Path}",
                http.Request.Method, http.Request.Path);

            if (!http.Response.HasStarted)
                http.Response.StatusCode = 499;

            return true;
        }

        var (status, code, title, errors) = Map(exception);

        if (status >= 500)
            logger.LogError(exception, "Server error {Status} {Code}: {ExceptionType}",
                status, code, exception.GetType().Name);
        else
            logger.LogWarning("Client error {Status} {Code}: {ExceptionType} - {Message}",
                status, code, exception.GetType().Name, exception.Message);

        await ProblemResponses.WriteAsync(http, status, code, title, errors, ct);
        return true;
    }

    private static (int Status, string Code, string Title, IDictionary<string, string[]>? Errors) Map(
        Exception exception) => exception switch
        {
            ValidationException ex => (
                StatusCodes.Status400BadRequest,
                "validation.failed",
                "Validation failed",
                ex.Errors.ToDictionary(error => error.Key, error => error.Value)),

            DomainException ex => FromDomain(ex),

            // The UnitOfWork already turns this into a DomainException. This is only a safety net.
            DbUpdateConcurrencyException => (
                StatusCodes.Status409Conflict,
                "identity.concurrency_conflict",
                "The record was changed by someone else. Reload it and try again.",
                null),

            BadHttpRequestException ex => (
                ex.StatusCode,
                "request.invalid",
                "The request could not be read.",
                null),

            // Never show the real message of an unexpected error to the client
            _ => (
                StatusCodes.Status500InternalServerError,
                "server.error",
                "An unexpected error occurred.",
                null)
        };

    private static (int Status, string Code, string Title, IDictionary<string, string[]>? Errors) FromDomain(
        DomainException ex) => ex.Kind switch
        {
            DomainErrorKind.Validation => (StatusCodes.Status400BadRequest, ex.Code, ex.Message, null),
            DomainErrorKind.NotFound => (StatusCodes.Status404NotFound, ex.Code, ex.Message, null),

            // The body of a 403 is generic. It never says what was missing.
            DomainErrorKind.Forbidden => (StatusCodes.Status403Forbidden, ex.Code, "You are not allowed to do this.", null),

            _ => (StatusCodes.Status409Conflict, ex.Code, ex.Message, null)
        };
}