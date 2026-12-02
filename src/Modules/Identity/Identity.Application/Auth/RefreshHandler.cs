using ERP.SharedKernel.Results;
using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Application.Options;
using Identity.Domain.Sessions;
using Microsoft.Extensions.Options;

namespace Identity.Application.Auth;

public sealed class RefreshHandler(
    ISessionRepository sessions,
    IUserRepository users,
    ITokenService tokens,
    IClock clock,
    IUnitOfWork uow,
    IOptions<TokenLifetimeOptions> tokenOptions)
{
    public async Task<Result<AuthTokens>> HandleAsync(string? rawRefreshToken, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
            return Result.Failure<AuthTokens>(AuthErrors.InvalidRefreshToken);

        var now = clock.UtcNow;
        var options = tokenOptions.Value;
        var presentedHash = tokens.HashRefreshToken(rawRefreshToken);

        var session = await sessions.GetByRefreshTokenHashAsync(presentedHash, ct);
        if (session is null)
            return Result.Failure<AuthTokens>(AuthErrors.InvalidRefreshToken);

        var next = tokens.CreateRefreshToken();

        var rotation = session.Rotate(
            presentedHash, 
            next.Hash,
            options.RefreshTokenLifetime, options.RefreshReuseGraceWindow, now
        );

        if (!rotation.IsSuccess)
        {
            // If reuse was detected the session is now revoked. That must still be saved.
            await uow.SaveChangesAsync(ct);
            return Result.Failure<AuthTokens>(AuthErrors.InvalidRefreshToken);
        }

        var user = await users.GetByIdAsync(session.UserId, ct);
        if (user is null || !user.CanSignIn)
        {
            session.Revoke(SessionRevokeReason.UserDeactivated, now);
            await uow.SaveChangesAsync(ct);
            return Result.Failure<AuthTokens>(AuthErrors.InvalidRefreshToken);
        }

        var access = tokens.CreateAccessToken(user.Id, session.Id, user.MustChangePassword);

        await uow.SaveChangesAsync(ct);

        return Result.Success(new AuthTokens(
            access.Value, 
            access.ExpiresAt,
            next.RawValue, 
            rotation.NewToken!.ExpiresAt,
            user.MustChangePassword
         ));
    }
}