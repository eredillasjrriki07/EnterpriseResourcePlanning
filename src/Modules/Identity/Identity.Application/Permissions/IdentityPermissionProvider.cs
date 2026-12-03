using Identity.Contracts.Permissions;

namespace Identity.Application.Permissions;

public sealed class IdentityPermissionProvider : IPermissionProvider
{
    public IEnumerable<PermissionDeclaration> GetPermissions() =>
    [
        new(IdentityPermissions.UsersView, "List and view users"),
        new(IdentityPermissions.UsersInvite, "Invite users and resend invitations"),
        new(IdentityPermissions.UsersEdit, "Edit a user's display name"),
        new(IdentityPermissions.UsersDeactivate, "Deactivate and reactivate users"),
        new(IdentityPermissions.UsersUnlock, "Unlock locked accounts"),
        new(IdentityPermissions.RoleAssignmentsManage, "Add and remove role assignments"),
        new(IdentityPermissions.RolesView, "View roles"),
        new(IdentityPermissions.RolesManage, "Create, edit, and delete roles; set their permissions"),
        new(IdentityPermissions.PermissionsView, "View the permission catalog"),
        new(IdentityPermissions.SessionsRevoke, "Revoke another user's sessions"),
        new(IdentityPermissions.AuditView, "Query the audit log")
    ];
}