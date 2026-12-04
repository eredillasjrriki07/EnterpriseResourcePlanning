using Identity.Application.Abstractions;
using Identity.Contracts.Permissions;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public sealed class PermissionCatalog(IdentityDbContext db) : IPermissionCatalog
{
    // Codes that exist in code today. Obsolete codes are left out.
    public async Task<IReadOnlySet<string>> GetActiveCodesAsync(CancellationToken ct)
    {
        var codes = await db.Permissions
            .AsNoTracking()
            .Where(p => !p.IsObsolete)
            .Select(p => p.Code)
            .ToListAsync(ct);

        return codes.ToHashSet();
    }

    public async Task<IReadOnlyList<PermissionInfo>> GetAllAsync(CancellationToken ct) =>
        await db.Permissions
            .AsNoTracking()
            .OrderBy(p => p.Code)
            .Select(p => new PermissionInfo(p.Code, p.Description, p.IsObsolete))
            .ToListAsync(ct);

    // Runs at every startup. Does not call SaveChanges; IdentityStartup saves.
    public async Task SyncAsync(IReadOnlyCollection<PermissionDeclaration> declared, CancellationToken ct)
    {
        var stored = await db.Permissions.ToDictionaryAsync(p => p.Code, ct);
        var declaredByCode = declared.ToDictionary(d => d.Code);

        // 1. Declared in code: add it, or update it and clear the obsolete flag
        foreach (var declaration in declared)
        {
            if (stored.TryGetValue(declaration.Code, out var row))
                row.Update(declaration.Description);
            else
                db.Permissions.Add(new PermissionEntry(declaration.Code, declaration.Description));
        }

        // 2. Stored but no longer declared: flag it. Nothing is deleted.
        foreach (var row in stored.Values.Where(r => !declaredByCode.ContainsKey(r.Code)))
            row.MarkObsolete();
    }
}