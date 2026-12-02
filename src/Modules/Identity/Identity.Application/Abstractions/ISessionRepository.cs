using Identity.Domain.Sessions;

namespace Identity.Application.Abstractions;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(Guid id, CancellationToken ct); // includes RefreshTokens
    Task<Session?> GetByRefreshTokenHashAsync(string tokenHash, CancellationToken ct);
    Task<IReadOnlyList<Session>> GetActiveByUserAsync(Guid userId, DateTimeOffset now, CancellationToken ct);

    void Add(Session session);
}