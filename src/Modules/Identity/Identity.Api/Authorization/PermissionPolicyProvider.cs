using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace Identity.Api.Authorization;

// ASP.NET Core normally needs every policy registered by name. We have hundreds of permissions
// (and other modules add more), so policies named "perm:<code>" are built on the fly.
public sealed class PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _default = new(options);
    private readonly ConcurrentDictionary<string, AuthorizationPolicy> _policies = new();
    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => _default.GetDefaultPolicyAsync();

    // The fallback policy: every endpoint requires a signed-in user unless it says [AllowAnonymous]
    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _default.GetFallbackPolicyAsync();

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(HasPermissionAttribute.PolicyPrefix, StringComparison.Ordinal))
            return _default.GetPolicyAsync(policyName);

        var policy = _policies.GetOrAdd(policyName, name =>
        {
            var permission = name[HasPermissionAttribute.PolicyPrefix.Length..];

            return new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(permission))
                .Build();
        });

        return Task.FromResult<AuthorizationPolicy?>(policy);
    }
}