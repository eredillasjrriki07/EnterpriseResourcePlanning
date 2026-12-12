namespace Identity.Application.Abstractions;

public enum LinkPurpose { Invitation, PasswordReset }

public interface IOneTimeTokenService
{
    // Returns the raw token. Invalidates any older token with the same purpose for this user.
    Task<string> CreateAsync(Guid userId, LinkPurpose purpose, TimeSpan lifetime, CancellationToken ct);

    // Single use. Returns the user id, or null if the token is unknown, used or expired.
    Task<Guid?> ConsumeAsync(string token, LinkPurpose purpose, CancellationToken ct);

    // Looks at a token WITHOUT using it up. Returns the user id, or null if the token is unknown,
    // used, replaced or expired. For the page that opens when someone clicks the link in an email.
    Task<Guid?> PeekAsync(string token, LinkPurpose purpose, CancellationToken ct);

    Task InvalidateAllAsync(Guid userId, CancellationToken ct);
}