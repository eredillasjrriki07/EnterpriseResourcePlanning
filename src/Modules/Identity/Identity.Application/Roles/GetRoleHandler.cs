using Identity.Application.Abstractions;
using Identity.Domain.Exceptions;

namespace Identity.Application.Roles;

public sealed class GetRoleHandler(IRoleQueries queries)
{
    public async Task<RoleDetails> HandleAsync(Guid id, CancellationToken ct) =>
        await queries.GetAsync(id, ct) ?? throw IdentityErrors.RoleNotFound();
}