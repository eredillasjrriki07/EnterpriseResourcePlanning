using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using Identity.Domain.Events;
using Identity.Domain.Exceptions;

namespace Identity.Domain.Roles;

public sealed class Role : AggregateRoot<Guid>
{
    private readonly HashSet<PermissionCode> _permissions = [];

    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = string.Empty;
    public bool IsSystem { get; private set; }

    public IReadOnlyCollection<PermissionCode> Permissions => _permissions;

    public bool IsSuperAdmin => IsSystem && Name == SystemRoles.SuperAdmin;

    private Role() { }   // EF Core

    // A custom role created by an admin
    public static Role Create(string name, string? description, IEnumerable<PermissionCode> permissions, Guid actorId, DateTimeOffset now)
    {
        var role = new Role
        {
            Id = GuidV7.New(),
            Name = NormalizeName(name),
            Description = NormalizeDescription(description),
            IsSystem = false
        };

        foreach (var p in permissions) role._permissions.Add(p);

        role.Raise(new RoleCreated(GuidV7.New(), now, role.Id, actorId));
        return role;
    }

    // Seeded at startup (Super Admin, User Admin, Auditor). Seeding is not audited.
    public static Role CreateSystem(string name, string description, IEnumerable<PermissionCode> permissions)
    {
        var role = new Role
        {
            Id = GuidV7.New(),
            Name = NormalizeName(name),
            Description = NormalizeDescription(description),
            IsSystem = true
        };

        foreach (var p in permissions) role._permissions.Add(p);
        return role;
    }

    public void UpdateDetails(string name, string? description, Guid actorId, DateTimeOffset now)
    {
        var newName = NormalizeName(name);
        var newDescription = NormalizeDescription(description);

        if (IsSystem && newName != Name)
            throw IdentityErrors.SystemRoleProtected();   // system roles can't be renamed

        if (newName == Name && newDescription == Description) return;

        var (oldName, oldDescription) = (Name, Description);
        Name = newName;
        Description = newDescription;

        Raise(new RoleUpdated(GuidV7.New(), now, Id, actorId,
            oldName, newName, oldDescription, newDescription));
    }

    // Replaces the whole permission set (PUT /roles/{id}/permissions)
    public void SetPermissions(IEnumerable<PermissionCode> permissions, Guid actorId, DateTimeOffset now)
    {
        if (IsSuperAdmin)
            throw IdentityErrors.SystemRoleProtected();   // Super Admin is locked

        ReplacePermissions(permissions.ToHashSet(), actorId, now);
    }

    // Startup catalog sync: Super Admin always holds the full catalog
    public void SyncSuperAdminPermissions(IEnumerable<PermissionCode> fullCatalog, DateTimeOffset now)
    {
        if (!IsSuperAdmin)
            throw new InvalidOperationException("Only the Super Admin role is synced with the catalog.");

        ReplacePermissions(fullCatalog.ToHashSet(), actorId: null, now);
    }

    // The "role in use" check needs a database query, so the Application layer does that first.
    public void MarkDeleted(Guid actorId, DateTimeOffset now)
    {
        if (IsSystem)
            throw IdentityErrors.SystemRoleProtected();

        Raise(new RoleDeleted(GuidV7.New(), now, Id, actorId));
    }

    private void ReplacePermissions(HashSet<PermissionCode> newSet, Guid? actorId, DateTimeOffset now)
    {
        var toAdd = newSet.Except(_permissions).ToList();
        var toRemove = _permissions.Except(newSet).ToList();

        if (toAdd.Count == 0 && toRemove.Count == 0) return;

        // Only the differences are touched. Clearing the set and adding everything again would make
        // EF Core see "delete and insert the same row" for permissions that did not change.
        foreach (var permission in toRemove) _permissions.Remove(permission);
        foreach (var permission in toAdd) _permissions.Add(permission);

        Raise(new RolePermissionsChanged(GuidV7.New(), now, Id, actorId, toAdd.Select(p => p.Value).ToList(), toRemove.Select(p => p.Value).ToList()));
    }

    private static string NormalizeName(string? value)
    {
        var name = value?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 100)
            throw IdentityErrors.InvalidRoleName();
        return name;
    }

    private static string NormalizeDescription(string? value)
    {
        var description = (value ?? string.Empty).Trim();

        if (description.Length > 500)
            throw IdentityErrors.InvalidRoleDescription();

        return description;
    }
}