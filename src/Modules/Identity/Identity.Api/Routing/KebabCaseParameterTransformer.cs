using Microsoft.AspNetCore.Routing;
using System.Text.RegularExpressions;

namespace Identity.Api.Routing;

// AuditLogsController becomes /audit-logs (the spec wants plural kebab-case URLs)
public sealed partial class KebabCaseParameterTransformer : IOutboundParameterTransformer
{
    public string? TransformOutbound(object? value) =>
        value is null
            ? null
            : Pattern().Replace(value.ToString()!, "$1-$2").ToLowerInvariant();

    [GeneratedRegex("([a-z])([A-Z])")]
    private static partial Regex Pattern();
}