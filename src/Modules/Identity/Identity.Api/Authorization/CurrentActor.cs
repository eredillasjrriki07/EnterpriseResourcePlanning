using Identity.Application.Abstractions;
using Identity.Contracts;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Identity.Api.Authorization;

public sealed class CurrentActor(IHttpContextAccessor accessor, IPermissionResolver resolver) : ICurrentActor
{
    private static readonly IReadOnlySet<string> NoPermissions = new HashSet<string>();

    private IReadOnlySet<string> _permissions = NoPermissions;
    private bool _loaded;

    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true && Id != Guid.Empty;

    public Guid Id => ReadGuid("sub") ?? Guid.Empty;

    // Without a signed-in user (login, background work) the caller is the system
    public ActorType Type => IsAuthenticated ? ActorType.User : ActorType.System;

    public Guid? SessionId => ReadGuid("sid");

    public Guid? ActingFor => null;   // delegation arrives in Phase 3

    public bool Has(string permission) => IsAuthenticated && _permissions.Contains(permission);

    // The MVP has only Global assignments, so a scope changes nothing yet (Phase 2)
    public bool Has(string permission, ScopeRef scope) => Has(permission);

    // The permissions come from the cache (or the database on a miss). Has(...) is not async,
    // so they are loaded once per request, before anything asks.
    public async Task LoadAsync(CancellationToken ct)
    {
        if (_loaded || !IsAuthenticated)
            return;

        _permissions = await resolver.GetEffectivePermissionsAsync(Id, ct);
        _loaded = true;
    }

    private Guid? ReadGuid(string claimType) =>
        Guid.TryParse(Principal?.FindFirst(claimType)?.Value, out var value) ? value : null;
}