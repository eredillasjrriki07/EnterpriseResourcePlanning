using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using System.Collections.Concurrent;

namespace Identity.Infrastructure.Caching;

public sealed class InMemoryRevocationCache(IClock clock) : IRevocationCache
{
    private readonly ConcurrentDictionary<Guid, byte> _deactivatedUsers = new();

    // session id -> until when we must remember it
    private readonly ConcurrentDictionary<Guid, DateTimeOffset> _revokedSessions = new();

    public bool IsUserDeactivated(Guid userId) => _deactivatedUsers.ContainsKey(userId);

    public bool IsSessionRevoked(Guid sessionId) =>
        _revokedSessions.TryGetValue(sessionId, out var until) && until > clock.UtcNow;

    public void MarkUserDeactivated(Guid userId) => _deactivatedUsers[userId] = 0;

    public void UnmarkUserDeactivated(Guid userId) => _deactivatedUsers.TryRemove(userId, out _);

    public void MarkSessionRevoked(Guid sessionId, TimeSpan remember)
    {
        var now = clock.UtcNow;

        _revokedSessions[sessionId] = now + remember;

        // Forget sessions whose access tokens have expired anyway, so the list stays small
        foreach (var entry in _revokedSessions)
        {
            if (entry.Value <= now)
                _revokedSessions.TryRemove(entry.Key, out _);
        }
    }
}