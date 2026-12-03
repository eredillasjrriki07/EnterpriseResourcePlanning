using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Domain.Exceptions;

namespace Identity.Application.Me;

public sealed class GetMeHandler(
    IUserQueries queries,
    IPermissionResolver permissionResolver,
    ICurrentActor actor
)
{
    public async Task<MeResponse> HandleAsync(CancellationToken ct)
    {
        var user = await queries.GetAsync(actor.Id, ct)
            ?? throw IdentityErrors.UserNotFound();

        var permissions = await permissionResolver.GetEffectivePermissionsAsync(actor.Id, ct);

        return new MeResponse(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Status,
            user.MustChangePassword,
            user.LastLoginAt,
            user.RoleAssignments,
            permissions.OrderBy(code => code, StringComparer.Ordinal).ToList()
        );
    }
}