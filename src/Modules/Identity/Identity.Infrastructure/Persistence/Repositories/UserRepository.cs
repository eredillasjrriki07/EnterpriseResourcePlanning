using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(IdentityDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Users
            .Include(u => u.RoleAssignments)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByEmailAsync(Email email, CancellationToken ct) =>
        db.Users
            .Include(u => u.RoleAssignments)
            .FirstOrDefaultAsync(u => u.Email.Value == email.Value, ct);

    public Task<bool> EmailExistsAsync(Email email, CancellationToken ct) =>
        db.Users.AnyAsync(u => u.Email.Value == email.Value, ct);

    public Task<bool> AnyAsync(CancellationToken ct) =>
        db.Users.AnyAsync(ct);

    // For the "last active Super Admin" rule
    public Task<int> CountActiveWithRoleAsync(Guid roleId, CancellationToken ct) =>
        db.Users.CountAsync(
            u => u.Status == UserStatus.Active && u.RoleAssignments.Any(a => a.RoleId == roleId),
            ct
        );

    // Optimistic concurrency: compare against the version the client saw, not the one just loaded
    public void SetExpectedVersion(User user, string version)
    {
        if (!uint.TryParse(version, out var expected))
            throw ValidationException.ForField("version", "The version is not valid.");

        var entry = db.Entry(user);

        entry.Property<uint>("xmin").OriginalValue = expected;

        // Make sure the Users row is always updated, so the version check really runs
        entry.Property(u => u.DisplayName).IsModified = true;
    }

    public void Add(User user) => db.Users.Add(user);
}