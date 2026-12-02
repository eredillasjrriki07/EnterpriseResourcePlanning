using Identity.Domain.Roles;

namespace Identity.Application.Abstractions;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Role?> GetByNameAsync(string name, CancellationToken ct);
    Task<IReadOnlyList<Role>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct);
    Task<bool> NameExistsAsync(string name, Guid? excludingId, CancellationToken ct);
    Task<bool> IsInUseAsync(Guid roleId, CancellationToken ct); // any user has this role

    void SetExpectedVersion(Role role, string version);
    void Add(Role role);
    void Remove(Role role);
}