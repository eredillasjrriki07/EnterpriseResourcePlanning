using Microsoft.AspNetCore.Http;
using System.Diagnostics;

namespace Identity.Api.Web;

internal static class Correlation
{
    // The same value is used in the error body (traceId) and in the audit log (correlation id),
    // so a support request can be traced from one to the other.
    public static string GetId(HttpContext http) =>
        Activity.Current?.TraceId.ToString() ?? http.TraceIdentifier;
}
