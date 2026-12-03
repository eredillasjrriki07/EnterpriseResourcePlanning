using Identity.Application.Abstractions;
using Identity.Application.Options;
using Microsoft.Extensions.Options;

namespace Identity.Application.Permissions;

public sealed class PermissionResolver(
    IPermissionCache cache,
    IPermissionStore store,
    IOptions<PermissionCacheOptions> options
) : IPermissionResolver
{
    public async Task<IReadOnlySet<string>> GetEffectivePermissionsAsync(Guid userId, CancellationToken ct)
    {
        if (cache.TryGet(userId, out var cached))
            return cached;

        var loaded = await store.LoadEffectivePermissionsAsync(userId, ct);

        // The TTL is a safety net. Events clear the entry sooner.
        cache.Set(userId, loaded, options.Value.Ttl);
        return loaded;
    }
}