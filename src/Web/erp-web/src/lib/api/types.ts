// Mirrors the API's responses. Dates arrive as ISO text, enums as names.

export type UserStatus = 'Invited' | 'Active' | 'Deactivated';

export interface PagedResult<T> {
  items: T[];
  page: number;
  size: number;
  totalCount: number;
}

// ---------- Auth ----------

export interface TokenResponse {
  accessToken: string;
  accessTokenExpiresAt: string;
  mustChangePassword: boolean;
  // Only present when the client asks for body transport. Browsers get a cookie instead.
  refreshToken?: string;
  refreshTokenExpiresAt?: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface AcceptInvitationRequest {
  token: string;
  password: string;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ResetPasswordRequest {
  token: string;
  newPassword: string;
}

// ---------- Me ----------

export interface RoleAssignmentView {
  assignmentId: string;
  roleId: string;
  roleName: string;
  scopeType: string;
  scopeId: string | null;
}

export interface Me {
  id: string;
  email: string;
  displayName: string;
  status: UserStatus;
  mustChangePassword: boolean;
  lastLoginAt: string | null;
  roles: RoleAssignmentView[];
  permissions: string[];
}

export interface MySession {
  id: string;
  ipAddress: string | null;
  userAgent: string | null;
  createdAt: string;
  absoluteExpiresAt: string;
  isCurrent: boolean;
}

// ---------- Users ----------

// ---------- Users ----------

export interface UserListItem {
  id: string;
  email: string;
  displayName: string;
  status: UserStatus;
  lastLoginAt: string | null;
  roles: string[]; // the names of the roles the user holds
  lockedUntil: string | null; // set only while the account is locked
}

export interface UserDetails {
  id: string;
  email: string;
  displayName: string;
  status: UserStatus;
  mustChangePassword: boolean;
  createdAt: string;
  lastLoginAt: string | null;
  lockedUntil: string | null; // set only while the account is locked
  roleAssignments: RoleAssignmentView[];
  version: string; // sent back in PUT /users/{id}
}

export interface InviteUserRequest {
  email: string;
  displayName: string;
  roleIds: string[];
}

export interface InviteUserResponse {
  userId: string;
}

export interface UpdateUserRequest {
  displayName: string;
  version: string;
}

export interface AssignRoleResponse {
  assignmentId: string;
}

// One active session of another user, as an administrator sees it
export interface UserSession {
  id: string;
  ipAddress: string | null;
  userAgent: string | null;
  createdAt: string;
  absoluteExpiresAt: string;
}

// ---------- Roles and permissions ----------

export interface RoleListItem {
  id: string;
  name: string;
  description: string;
  isSystem: boolean;
  permissionCount: number;
}

export interface RoleDetails {
  id: string;
  name: string;
  description: string;
  isSystem: boolean;
  permissions: string[];
  version: string; // sent back in PUT /roles/{id} and PUT /roles/{id}/permissions
}

export interface PermissionInfo {
  code: string;
  description: string;
  isObsolete: boolean;
}

// ---------- Audit ----------

export interface AuditLogItem {
  id: string;
  occurredAt: string;
  actorId: string | null;
  actorEmail: string | null;
  actorName: string | null;
  action: string;
  subjectId: string | null;
  subjectName: string | null;
  outcome: string;
  ipAddress: string | null;
  userAgent: string | null;
  correlationId: string | null;
  detailsJson: string | null;
}