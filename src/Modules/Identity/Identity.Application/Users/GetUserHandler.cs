using Identity.Application.Abstractions;
using Identity.Domain.Exceptions;

namespace Identity.Application.Users;

public sealed class GetUserHandler(IUserQueries queries)
{
    public async Task<UserDetails> HandleAsync(Guid id, CancellationToken ct) =>
        await queries.GetAsync(id, ct) ?? throw IdentityErrors.UserNotFound();
}