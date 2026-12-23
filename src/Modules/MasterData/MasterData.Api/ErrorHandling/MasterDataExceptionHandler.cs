using MasterData.Api.Web;
using MasterData.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MasterData.Api.ErrorHandling;

// Only adds the per-field errors of this module's ValidationException. Everything else, DomainException
// included, goes on to the global handler in Identity.Api.
public sealed class MasterDataExceptionHandler(ILogger<MasterDataExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
    {
        if (exception is not ValidationException validation)
            return false;

        logger.LogWarning("Client error {Status} {Code}: fields {Fields}",
            StatusCodes.Status400BadRequest, validation.Code, string.Join(", ", validation.Errors.Keys));

        await ProblemResponses.WriteAsync(
            http, StatusCodes.Status400BadRequest, validation.Code, "Validation failed",
            validation.Errors.ToDictionary(error => error.Key, error => error.Value), ct);

        return true;
    }
}
