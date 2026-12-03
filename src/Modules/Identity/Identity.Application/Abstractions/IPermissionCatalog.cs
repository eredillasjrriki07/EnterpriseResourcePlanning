using Identity.Contracts.Permissions;

namespace Identity.Application.Abstractions;

public sealed record PermissionInfo(string Code, string Description, bool IsObsolete);

public interface IPermissionCatalog
{
    // Codes that exist in code today. Obsolete codes are left out.
    Task<IReadOnlySet<string>> GetActiveCodesAsync(CancellationToken ct);
    Task<IReadOnlyList<PermissionInfo>> GetAllAsync(CancellationToken ct);

    // Startup sync. Adds new codes, updates descriptions, clears the obsolete flag on declared codes,
    // and flags every stored code that is no longer declared as obsolete. Does not call SaveChanges.
    Task SyncAsync(IReadOnlyCollection<PermissionDeclaration> declared, CancellationToken ct);
}
