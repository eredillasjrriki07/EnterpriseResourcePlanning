using Microsoft.AspNetCore.Http;
using System.Diagnostics;

namespace MasterData.Api.Web;

internal static class Correlation
{
    // The same value as in Identity: the error body (traceId) and both audit logs can be matched
    public static string GetId(HttpContext http) =>
        Activity.Current?.TraceId.ToString() ?? http.TraceIdentifier;
}
