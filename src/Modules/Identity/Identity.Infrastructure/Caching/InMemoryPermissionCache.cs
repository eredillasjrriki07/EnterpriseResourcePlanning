using Identity.Application.Abstractions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using System.Diagnostics.CodeAnalysis;

namespace Identity.Infrastructure.Caching;

public sealed class InMemoryPermissionCache(IMemoryCache cache) : IPermissionCache
{
    private readonly object _lock = new();

    // Every entry is tied to this token. Cancelling it removes all entries at once.
    private CancellationTokenSource _allEntries = new();

    public bool TryGet(Guid userId, [NotNullWhen(true)] out IReadOnlySet<string>? permissions)
    {
        var found = cache.TryGetValue<IReadOnlySet<string>>(Key(userId), out var value);
        permissions = value;
        return found && value is not null;
    }

    public void Set(Guid userId, IReadOnlySet<string> permissions, TimeSpan ttl)
    {
        var entryOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(ttl);

        lock (_lock)
            entryOptions.AddExpirationToken(new CancellationChangeToken(_allEntries.Token));

        cache.Set(Key(userId), permissions, entryOptions);
    }

    public void Invalidate(Guid userId) => cache.Remove(Key(userId));

    // IMemoryCache can't be cleared, so we cancel the shared token and start a new one
    public void InvalidateAll()
    {
        CancellationTokenSource old;

        lock (_lock)
        {
            old = _allEntries;
            _allEntries = new CancellationTokenSource();
        }

        old.Cancel();
        old.Dispose();
    }

    private static string Key(Guid userId) => $"identity:permissions:{userId:N}";
}