namespace Identity.Contracts.Permissions;

public interface IPermissionProvider
{
    IEnumerable<PermissionDeclaration> GetPermissions();
}
