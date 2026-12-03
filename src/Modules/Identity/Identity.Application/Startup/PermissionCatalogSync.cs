using Identity.Application.Abstractions;
using Identity.Contracts.Permissions;
using Identity.Domain.Roles;

namespace Identity.Application.Startup;

public sealed class PermissionCatalogSync(
    IEnumerable<IPermissionProvider> providers,
    IPermissionCatalog catalog
)
{
    // Returns every declared code, for the role seeder
    public async Task<IReadOnlyList<PermissionCode>> RunAsync(CancellationToken ct)
    {
        var declared = providers.SelectMany(provider => provider.GetPermissions()).ToList();

        // Fail fast on a badly formed code
        var codes = declared.Select(declaration => PermissionCode.Create(declaration.Code)).ToList();

        var duplicate = codes.GroupBy(code => code).FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new InvalidOperationException(
                $"The permission '{duplicate.Key}' is declared more than once.");

        await catalog.SyncAsync(declared, ct);
        return codes;
    }
}