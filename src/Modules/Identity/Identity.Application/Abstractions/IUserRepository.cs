using Identity.Domain.Users;

namespace Identity.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct); // includes RoleAssignments
    Task<User?> GetByEmailAsync(Email email, CancellationToken ct);
    Task<bool> EmailExistsAsync(Email email, CancellationToken ct);
    Task<bool> AnyAsync(CancellationToken ct); // are there any users at all?

    // For the "last active Super Admin" rule
    Task<int> CountActiveWithRoleAsync(Guid roleId, CancellationToken ct);

    // Optimistic concurrency: the version the client last saw (from GET /users/{id})
    void SetExpectedVersion(User user, string version);

    void Add(User user);
}