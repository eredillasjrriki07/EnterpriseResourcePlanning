namespace Identity.Contracts.Permissions;

public static class IdentityPermissions
{
    public const string UsersView = "identity.users.view";
    public const string UsersInvite = "identity.users.invite";
    public const string UsersEdit = "identity.users.edit";
    public const string UsersDeactivate = "identity.users.deactivate";
    public const string UsersUnlock = "identity.users.unlock";
    public const string RoleAssignmentsManage = "identity.role-assignments.manage";
    public const string RolesView = "identity.roles.view";
    public const string RolesManage = "identity.roles.manage";
    public const string PermissionsView = "identity.permissions.view";
    public const string SessionsRevoke = "identity.sessions.revoke";
    public const string AuditView = "identity.audit.view";
}
