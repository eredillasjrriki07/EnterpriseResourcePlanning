using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts.Permissions;
using Identity.Domain.Roles;

namespace Identity.Application.Startup;

public sealed class SystemRoleSeeder(
    IRoleRepository roles, 
    IClock clock
)
{
    private static readonly string[] UserAdminPermissions =
    [
        IdentityPermissions.UsersView,
        IdentityPermissions.UsersInvite,
        IdentityPermissions.UsersEdit,
        IdentityPermissions.UsersDeactivate,
        IdentityPermissions.UsersUnlock,
        IdentityPermissions.RoleAssignmentsManage,
        IdentityPermissions.RolesView,
        IdentityPermissions.SessionsRevoke
    ];

    public async Task RunAsync(IReadOnlyList<PermissionCode> catalog, CancellationToken ct)
    {
        await EnsureSuperAdminAsync(catalog, ct);

        await EnsureRoleAsync(
            SystemRoles.UserAdmin,
            "Manages users and their role assignments.",
            UserAdminPermissions.Select(PermissionCode.Create),
            ct
        );

        // Read-only: every "view" permission, which includes the audit log
        // New copies of the codes: EF Core lets only one role own an object, so sharing them with
        // Super Admin would leave Super Admin without them on the first start.
        await EnsureRoleAsync(
            SystemRoles.Auditor,
            "Read-only access, including the audit log.",
            catalog
                .Where(code => code.Value.EndsWith(".view", StringComparison.Ordinal))
                .Select(code => PermissionCode.Create(code.Value)),
            ct
        );
    }

    // Super Admin always holds the full catalog, so it is synced on every startup
    private async Task EnsureSuperAdminAsync(IReadOnlyList<PermissionCode> catalog, CancellationToken ct)
    {
        var role = await roles.GetByNameAsync(SystemRoles.SuperAdmin, ct);

        if (role is null)
        {
            roles.Add(Role.CreateSystem(SystemRoles.SuperAdmin, "Full access. Always holds every permission.", catalog));
            return;
        }

        role.SyncSuperAdminPermissions(catalog, clock.UtcNow);
    }

    // The other system roles are created once. After that, admins may edit their permissions.
    private async Task EnsureRoleAsync(string name, string description, IEnumerable<PermissionCode> permissions, CancellationToken ct)
    {
        if (await roles.GetByNameAsync(name, ct) is not null)
            return;

        roles.Add(Role.CreateSystem(name, description, permissions));
    }
}