using Identity.Application.Abstractions;
using Identity.Domain.Sessions;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

public sealed class SessionRepository(IdentityDbContext db) : ISessionRepository
{
    public Task<Session?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Sessions
            .Include(s => s.RefreshTokens)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    // The refresh endpoint only has the token. The token hash points to its session.
    public Task<Session?> GetByRefreshTokenHashAsync(string tokenHash, CancellationToken ct) =>
        db.Sessions
            .Include(s => s.RefreshTokens)
            .FirstOrDefaultAsync(s => s.RefreshTokens.Any(t => t.TokenHash == tokenHash), ct);

    public async Task<IReadOnlyList<Session>> GetActiveByUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct) =>
        await db.Sessions
            .Where(s => s.UserId == userId && s.RevokedAt == null && s.AbsoluteExpiresAt > now)
            .ToListAsync(ct);

    public void Add(Session session) => db.Sessions.Add(session);
}