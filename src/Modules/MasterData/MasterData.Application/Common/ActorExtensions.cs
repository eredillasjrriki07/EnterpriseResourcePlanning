using Identity.Contracts;

namespace MasterData.Application.Common;

public static class ActorExtensions
{
    // For permissions that depend on the request body. The endpoint's own permission is checked in Api.
    public static void Require(this ICurrentActor actor, string permission)
    {
        if (!actor.Has(permission))
            throw ApplicationErrors.Forbidden();
    }

    public static Guid? IdOrNull(this ICurrentActor actor) => actor.IsAuthenticated ? actor.Id : null;
}
