using Identity.Application.Abstractions;

namespace Identity.Application.Permissions;

public sealed class GetPermissionsHandler(IPermissionCatalog catalog)
{
    public async Task<IReadOnlyList<PermissionInfo>> HandleAsync(CancellationToken ct)
    {
        var all = await catalog.GetAllAsync(ct);

        return all
            .Where(permission => !permission.IsObsolete)
            .OrderBy(permission => permission.Code, StringComparer.Ordinal)
            .ToList();
    }
}