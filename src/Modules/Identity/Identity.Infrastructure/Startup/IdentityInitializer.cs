using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Options;
using Identity.Application.Startup;
using Identity.Domain.Users;
using Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Identity.Infrastructure.Startup;

public sealed class IdentityInitializer(
    IdentityStartup startup,
    IdentityDbContext db,
    IRevocationCache revocations,
    IOptions<TokenLifetimeOptions> tokenOptions,
    IClock clock)
{
    public async Task RunAsync(CancellationToken ct)
    {
        // Permission catalog, system roles, and the first admin. Safe to run on every start.
        await startup.RunAsync(ct);

        await RebuildRevocationCacheAsync(ct);
    }

    // The revocation cache lives in memory, so a restart empties it. Without this, a deactivated
    // user's access token would work again until it expires.
    private async Task RebuildRevocationCacheAsync(CancellationToken ct)
    {
        var now = clock.UtcNow;

        var deactivated = await db.Users
            .AsNoTracking()
            .Where(u => u.Status == UserStatus.Deactivated)
            .Select(u => u.Id)
            .ToListAsync(ct);

        foreach (var userId in deactivated)
            revocations.MarkUserDeactivated(userId);

        // Same length of time as when a session is revoked while the app runs: the life of an access token plus a minute
        var remember = tokenOptions.Value.AccessTokenLifetime + TimeSpan.FromMinutes(1);
        var since = now - remember;

        var revoked = await db.Sessions
            .AsNoTracking()
            .Where(s => s.RevokedAt != null && s.RevokedAt > since)
            .Select(s => new { s.Id, s.RevokedAt })
            .ToListAsync(ct);

        foreach (var session in revoked)
        {
            var remaining = session.RevokedAt!.Value + remember - now;

            if (remaining > TimeSpan.Zero)
                revocations.MarkSessionRevoked(session.Id, remaining);
        }
    }
}