using ERP.SharedKernel.Primitives;
using Identity.Domain.Users;

namespace Identity.Domain.Exceptions;

public static class IdentityErrors
{
    // Validation (400)
    public static DomainException InvalidEmail() =>
        new("identity.invalid_email", "The email address is not valid.", DomainErrorKind.Validation);

    public static DomainException InvalidDisplayName() =>
        new("identity.invalid_display_name", "Display name must be 1-100 characters.", DomainErrorKind.Validation);

    public static DomainException InvalidRoleName() =>
        new("identity.invalid_role_name", "Role name must be 1-100 characters.", DomainErrorKind.Validation);

    public static DomainException InvalidRoleDescription() =>
        new("identity.invalid_role_description", "Role description must be 500 characters or fewer.", DomainErrorKind.Validation);

    public static DomainException InvalidPermissionCode(string code) =>
        new("identity.invalid_permission_code", $"'{code}' is not a valid permission code.", DomainErrorKind.Validation);

    public static DomainException InvalidScope() =>
        new("identity.invalid_scope", "The scope is not valid.", DomainErrorKind.Validation);

    // Not found (404)
    public static DomainException AssignmentNotFound() =>
        new("identity.assignment_not_found", "Role assignment not found.", DomainErrorKind.NotFound);

    // Conflicts (409)
    public static DomainException SelfDeactivation() =>
        new("identity.self_deactivation", "You can't deactivate yourself.");

    public static DomainException InvalidUserState(string action, UserStatus status) =>
        new("identity.invalid_state", $"Can't {action} a user who is {status}.");

    public static DomainException DuplicateAssignment() =>
        new("identity.duplicate_assignment", "The user already has this role in this scope.");

    public static DomainException SystemRoleProtected() =>
        new("identity.system_role_protected", "System roles can't be renamed or deleted, and the Super Admin role can't be edited.");

    // Raised by the Application layer (they need database checks), kept here so codes live together
    public static DomainException EmailTaken() =>
        new("identity.email_taken", "That email is already in use.");

    public static DomainException LastSuperAdmin() =>
        new("identity.last_super_admin", "At least one active Super Admin must remain.");

    public static DomainException RoleInUse() =>
        new("identity.role_in_use", "The role is assigned to users and can't be deleted.");
}