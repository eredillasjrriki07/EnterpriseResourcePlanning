using Identity.Api.Web;
using Identity.Application.Audit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Identity.Api.Authorization;

public sealed class ProblemAuthorizationResultHandler(ILogger<ProblemAuthorizationResultHandler> logger) : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _default = new();

    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        // Signed in, but missing the permission
        if (authorizeResult.Forbidden)
        {
            await RecordAccessDeniedAsync(context, policy);

            // The body is generic. The missing permission is audited and logged, never returned.
            await ProblemResponses.WriteAsync(
                context,
                StatusCodes.Status403Forbidden,
                "auth.forbidden",
                "You don't have permission to do this.",
                ct: context.RequestAborted
            );

            return;
        }

        // Everything else (success, or not signed in, which JwtBearer answers with a 401)
        await _default.HandleAsync(next, context, policy, authorizeResult);
    }

    private async Task RecordAccessDeniedAsync(HttpContext context, AuthorizationPolicy policy)
    {
        var permission = string.Join(", ", policy.Requirements.OfType<PermissionRequirement>().Select(requirement => requirement.Permission));

        logger.LogWarning("Access denied on {Path}. Missing permission: {Permission}", context.Request.Path, permission);

        try
        {
            var audit = context.RequestServices.GetRequiredService<RecordAccessDeniedHandler>();
            await audit.HandleAsync(permission, context.Request.Path, context.RequestAborted);
        }
        catch (Exception ex)
        {
            // A problem with the audit write must not turn a clean 403 into a 500
            logger.LogError(ex, "The AccessDenied audit entry could not be written.");
        }
    }
}