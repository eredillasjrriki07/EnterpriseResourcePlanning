using ERP.SharedKernel.Primitives;
using Identity.Domain.Scopes;

namespace Identity.Domain.Users;

public sealed class RoleAssignment : Entity<Guid>
{
    public Guid RoleId { get; private set; }
    public Scope Scope { get; private set; } = default!;

    private RoleAssignment() { }   // EF Core

    internal RoleAssignment(Guid id, Guid roleId, Scope scope) : base(id)
    {
        RoleId = roleId;
        Scope = scope;
    }
    // Phase 3 adds: Source (Manual | Sso)
}
