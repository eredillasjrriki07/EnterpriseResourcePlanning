using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MasterData.Api.Web;

internal static class ProblemResponses
{
    // RFC 9457 ProblemDetails, plus a stable "code" the client can branch on, and a "traceId"
    public static ProblemDetails Create(HttpContext http, int status, string code, string title, IDictionary<string, string[]>? errors = null)
    {
        ProblemDetails problem = errors is null
            ? new ProblemDetails()
            : new ValidationProblemDetails(errors);

        problem.Status = status;
        problem.Title = title;
        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = Correlation.GetId(http);

        return problem;
    }

    public static async Task WriteAsync(HttpContext http, int status, string code, string title, IDictionary<string, string[]>? errors = null, CancellationToken ct = default)
    {
        if (http.Response.HasStarted)
            return;

        var problem = Create(http, status, code, title, errors);

        http.Response.StatusCode = status;

        await http.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null, contentType: "application/problem+json", ct);
    }
}
