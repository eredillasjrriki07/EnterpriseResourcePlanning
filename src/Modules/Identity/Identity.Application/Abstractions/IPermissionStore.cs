namespace Identity.Application.Abstractions;

public interface IPermissionStore
{
    // The union of the permissions of every role the user holds. Obsolete codes are left out.
    // Returns an empty set for a user who isn't Active.
    Task<IReadOnlySet<string>> LoadEffectivePermissionsAsync(Guid userId, CancellationToken ct);
}