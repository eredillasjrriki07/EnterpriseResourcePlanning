using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Domain.Roles;
using Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

public sealed class RoleRepository(IdentityDbContext db) : IRoleRepository
{
    // The role's permissions are an owned collection, so they load together with the role
    public Task<Role?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Roles.FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<Role?> GetByNameAsync(string name, CancellationToken ct) =>
        db.Roles.FirstOrDefaultAsync(r => r.Name == name, ct);

    public async Task<IReadOnlyList<Role>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var idList = ids.ToList();
        return await db.Roles.Where(r => idList.Contains(r.Id)).ToListAsync(ct);
    }

    // Compared without regard to case, so "Purchaser" and "purchaser" count as the same name
    public Task<bool> NameExistsAsync(string name, Guid? excludingId, CancellationToken ct)
    {
        var lowered = name.ToLowerInvariant();

        return db.Roles.AnyAsync(
            r => r.Name.ToLower() == lowered && (excludingId == null || r.Id != excludingId),
            ct
        );
    }

    public Task<bool> IsInUseAsync(Guid roleId, CancellationToken ct) =>
        db.Set<RoleAssignment>().AnyAsync(a => a.RoleId == roleId, ct);

    public void SetExpectedVersion(Role role, string version)
    {
        if (!uint.TryParse(version, out var expected))
            throw ValidationException.ForField("version", "The version is not valid.");

        var entry = db.Entry(role);

        entry.Property<uint>("xmin").OriginalValue = expected;

        // The permissions are in another table, so a permissions-only change would not touch the Roles row.
        // Marking one column as modified makes sure the row is updated and the version check runs.
        entry.Property(r => r.Name).IsModified = true;
    }

    public void Add(Role role) => db.Roles.Add(role);

    public void Remove(Role role) => db.Roles.Remove(role);
}