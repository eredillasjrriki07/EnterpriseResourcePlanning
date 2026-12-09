export const Permissions = {
  UsersView: 'identity.users.view',
  UsersInvite: 'identity.users.invite',
  UsersEdit: 'identity.users.edit',
  UsersDeactivate: 'identity.users.deactivate',
  UsersUnlock: 'identity.users.unlock',
  RoleAssignmentsManage: 'identity.role-assignments.manage',
  RolesView: 'identity.roles.view',
  RolesManage: 'identity.roles.manage',
  PermissionsView: 'identity.permissions.view',
  SessionsRevoke: 'identity.sessions.revoke',
  AuditView: 'identity.audit.view',
} as const;