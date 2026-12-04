using Identity.Application.Abstractions;
using Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public sealed class PermissionStore(IdentityDbContext db) : IPermissionStore
{
    public async Task<IReadOnlySet<string>> LoadEffectivePermissionsAsync(Guid userId, CancellationToken ct)
    {
        // Only Active users have permissions
        var isActive = await db.Users
            .AnyAsync(u => u.Id == userId && u.Status == UserStatus.Active, ct);

        if (!isActive)
            return new HashSet<string>();

        // 1. Which roles does the user hold?
        var roleIds = await db.Users
            .Where(u => u.Id == userId)
            .SelectMany(u => u.RoleAssignments)
            .Select(a => a.RoleId)
            .Distinct()
            .ToListAsync(ct);

        // 2. The union of the permission codes of those roles
        var codes = await db.Roles
            .Where(r => roleIds.Contains(r.Id))
            .SelectMany(r => r.Permissions)
            .Select(p => p.Value)
            .Distinct()
            .ToListAsync(ct);

        // 3. Drop obsolete codes: the code no longer exists, so no endpoint checks it
        var obsolete = await db.Permissions
            .Where(p => p.IsObsolete)
            .Select(p => p.Code)
            .ToListAsync(ct);

        return codes.Except(obsolete).ToHashSet();
    }
}