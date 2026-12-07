using Identity.Api.Web;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Api.Authorization;

public static class IdentityAuthorizationExtensions
{
    public static IServiceCollection AddIdentityAuthorization(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        // The signed-in user and the request details, for everything in Application and Infrastructure.
        // CurrentActor is registered under both names, so every asker gets the SAME object in a request.
        services.AddScoped<CurrentActor>();
        services.AddScoped<ICurrentActor>(provider => provider.GetRequiredService<CurrentActor>());
        services.AddScoped<IRequestContext, RequestContext>();

        services.AddAuthorization(options =>
        {
            // Every endpoint requires a signed-in user, unless it says [AllowAnonymous]
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationMiddlewareResultHandler, ProblemAuthorizationResultHandler>();

        return services;
    }
}