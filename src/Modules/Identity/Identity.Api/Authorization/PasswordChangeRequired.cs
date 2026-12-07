using Identity.Api.Web;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Identity.Api.Authorization;

// Put on the few actions that must keep working while the user still has to change the password:
// change-password, logout, and GET /me
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AllowWhenPasswordChangeRequiredAttribute : Attribute
{
}

public sealed class PasswordChangeRequiredMiddleware(RequestDelegate next)
{
    private const string ClaimType = "pwd_change_required";

    public async Task InvokeAsync(HttpContext context)
    {
        if (MustChangePassword(context.User) && !IsAllowed(context.GetEndpoint()))
        {
            await ProblemResponses.WriteAsync(
                context,
                StatusCodes.Status403Forbidden,
                "auth.password_change_required",
                "You must change your password before you continue.",
                ct: context.RequestAborted
            );

            return;
        }

        await next(context);
    }

    private static bool MustChangePassword(ClaimsPrincipal user) =>
        user.Identity?.IsAuthenticated == true &&
        bool.TryParse(user.FindFirst(ClaimType)?.Value, out var mustChange) &&
        mustChange;

    private static bool IsAllowed(Endpoint? endpoint) =>
        endpoint is null ||   // no endpoint matched: the normal 404 follows
        endpoint.Metadata.GetMetadata<AllowWhenPasswordChangeRequiredAttribute>() is not null;
}