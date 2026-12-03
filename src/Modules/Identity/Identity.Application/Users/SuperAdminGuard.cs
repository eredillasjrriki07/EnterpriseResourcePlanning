using Identity.Application.Abstractions;
using Identity.Domain.Exceptions;
using Identity.Domain.Roles;
using Identity.Domain.Users;

namespace Identity.Application.Users;

public sealed class SuperAdminGuard(IUserRepository users, IRoleRepository roles)
{
    // Call before deactivating a user
    public async Task EnsureCanDeactivateAsync(User user, CancellationToken ct)
    {
        var superAdminRoleId = await GetSuperAdminRoleIdAsync(ct);

        if (await IsLastActiveSuperAdminAsync(user, superAdminRoleId, ct))
            throw IdentityErrors.LastSuperAdmin();
    }

    // Call before removing a role assignment from a user
    public async Task EnsureCanRemoveRoleAsync(User user, Guid roleId, CancellationToken ct)
    {
        var superAdminRoleId = await GetSuperAdminRoleIdAsync(ct);

        if (roleId != superAdminRoleId)
            return;   // removing some other role, nothing to protect

        if (await IsLastActiveSuperAdminAsync(user, superAdminRoleId, ct))
            throw IdentityErrors.LastSuperAdmin();
    }

    private async Task<Guid> GetSuperAdminRoleIdAsync(CancellationToken ct)
    {
        var role = await roles.GetByNameAsync(SystemRoles.SuperAdmin, ct)
            ?? throw new InvalidOperationException("The Super Admin system role is missing. Check the startup seeding.");

        return role.Id;
    }

    private async Task<bool> IsLastActiveSuperAdminAsync(User user, Guid superAdminRoleId, CancellationToken ct)
    {
        // Only an active Super Admin counts toward the total
        if (user.Status != UserStatus.Active || !user.HasRole(superAdminRoleId))
            return false;

        var activeCount = await users.CountActiveWithRoleAsync(superAdminRoleId, ct);

        // This user is one of them, so a count of 1 means they're the last
        return activeCount <= 1;
    }
}