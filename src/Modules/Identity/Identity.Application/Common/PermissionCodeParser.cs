using Identity.Application.Abstractions;
using Identity.Domain.Roles;

namespace Identity.Application.Common;

public sealed class PermissionCodeParser(IPermissionCatalog catalog)
{
    public async Task<IReadOnlyList<PermissionCode>> ParseAsync(
        IEnumerable<string>? codes, CancellationToken ct)
    {
        // PermissionCode.Create rejects badly formed codes
        var parsed = (codes ?? []).Select(PermissionCode.Create).Distinct().ToList();

        var known = await catalog.GetActiveCodesAsync(ct);

        var unknown = parsed
            .Where(code => !known.Contains(code.Value))
            .Select(code => $"'{code.Value}' is not a known permission.")
            .ToArray();

        if (unknown.Length > 0)
            throw ValidationException.ForField("permissions", unknown);

        return parsed;
    }
}