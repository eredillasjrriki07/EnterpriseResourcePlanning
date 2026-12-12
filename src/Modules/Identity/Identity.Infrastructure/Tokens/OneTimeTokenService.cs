using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Tokens;

public sealed class OneTimeTokenService(IdentityDbContext db, IClock clock) : IOneTimeTokenService
{
    // No SaveChanges in any method here: the caller's unit of work saves.

    public async Task<string> CreateAsync(
        Guid userId, LinkPurpose purpose, TimeSpan lifetime, CancellationToken ct)
    {
        var now = clock.UtcNow;

        // A newer link replaces the older ones of the same kind
        var older = await db.OneTimeTokens
            .Where(t => t.UserId == userId && t.Purpose == purpose &&
                        t.UsedAt == null && t.InvalidatedAt == null)
            .ToListAsync(ct);

        foreach (var token in older)
            token.InvalidatedAt = now;

        var raw = TokenHashing.NewRandomToken();

        db.OneTimeTokens.Add(new OneTimeTokenRecord
        {
            Id = GuidV7.New(),
            UserId = userId,
            Purpose = purpose,
            TokenHash = TokenHashing.Sha256Hex(raw),   // the token itself is never stored
            CreatedAt = now,
            ExpiresAt = now + lifetime
        });

        return raw;   // goes into the email, and nowhere else
    }

    // Single use. Returns the user id, or null if the token is unknown, used, replaced or expired.
    public async Task<Guid?> ConsumeAsync(string token, LinkPurpose purpose, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var hash = TokenHashing.Sha256Hex(token);
        var now = clock.UtcNow;

        var record = await db.OneTimeTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.Purpose == purpose, ct);

        if (record is null ||
            record.UsedAt is not null ||
            record.InvalidatedAt is not null ||
            record.ExpiresAt <= now)
            return null;

        // Marked as used, but only saved with the rest of the use case. If a later step fails
        // (a weak password, for example), nothing is saved and the link still works.
        record.UsedAt = now;

        return record.UserId;
    }

    // The same checks as ConsumeAsync, but nothing is changed. AsNoTracking makes sure that
    // nothing is saved by accident.
    public async Task<Guid?> PeekAsync(string token, LinkPurpose purpose, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var hash = TokenHashing.Sha256Hex(token);
        var now = clock.UtcNow;

        return await db.OneTimeTokens
            .AsNoTracking()
            .Where(t => t.TokenHash == hash && t.Purpose == purpose && t.UsedAt == null && t.InvalidatedAt == null && t.ExpiresAt > now)
            .Select(t => (Guid?)t.UserId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task InvalidateAllAsync(Guid userId, CancellationToken ct)
    {
        var now = clock.UtcNow;

        var open = await db.OneTimeTokens
            .Where(t => t.UserId == userId && t.UsedAt == null && t.InvalidatedAt == null)
            .ToListAsync(ct);

        foreach (var token in open)
            token.InvalidatedAt = now;
    }
}