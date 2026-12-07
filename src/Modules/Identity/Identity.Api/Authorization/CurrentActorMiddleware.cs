using Microsoft.AspNetCore.Http;

namespace Identity.Api.Authorization;

// Runs after authentication and before authorization, so the permissions are ready
// for the permission checks and for the handlers that call actor.Has(...)
public sealed class CurrentActorMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, CurrentActor actor)
    {
        await actor.LoadAsync(context.RequestAborted);
        await next(context);
    }
}