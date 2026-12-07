using Identity.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace Identity.Api.Authorization;

public sealed class PermissionAuthorizationHandler(CurrentActor actor) : AuthorizationHandler<PermissionRequirement>
{
    // The permissions were loaded earlier by CurrentActorMiddleware
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (actor.Has(requirement.Permission))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}