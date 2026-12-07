using ERP.SharedKernel.Results;
using Identity.Api.Web;
using Identity.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Identity.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    // Result without a value: 204 on success
    protected IActionResult FromResult(Result result) =>
        result.IsSuccess ? NoContent() : Fail(result.Error);

    // Result with a value: 200 with the value on success
    protected IActionResult FromResult<T>(Result<T> result) =>
        result.IsSuccess ? Ok(result.Value) : Fail(result.Error);

    // Expected failures from the sign-in flows (AuthErrors), in the common error format
    protected IActionResult Fail(Error error)
    {
        var status = error == AuthErrors.InvalidCredentials || error == AuthErrors.InvalidRefreshToken
            ? StatusCodes.Status401Unauthorized
            : StatusCodes.Status400BadRequest;

        return ProblemResult(status, error.Code, error.Description);
    }

    protected IActionResult TooManyRequests(TimeSpan retryAfter)
    {
        Response.Headers.RetryAfter =
            ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);

        return ProblemResult(
            StatusCodes.Status429TooManyRequests, "rate_limit.exceeded", "Too many requests. Try again later.");
    }

    private ObjectResult ProblemResult(int status, string code, string title)
    {
        var problem = ProblemResponses.Create(HttpContext, status, code, title);

        return new ObjectResult(problem)
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }
}