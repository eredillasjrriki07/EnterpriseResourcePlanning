namespace Identity.Infrastructure.Persistence;

public static class UniqueIndexes
{
    public const string UserEmail = "UX_Users_Email";
    public const string RoleName = "UX_Roles_Name";
    public const string RoleAssignment = "UX_RoleAssignments_User_Role_Scope";
}