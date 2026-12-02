using ERP.Messaging;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using ERP.SharedKernel.Results;
using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Application.Options;
using Identity.Domain.Events;
using Identity.Domain.Sessions;
using Identity.Domain.Users;
using Microsoft.Extensions.Options;

namespace Identity.Application.Auth;

public sealed class LoginHandler(
    IUserRepository users,
    ISessionRepository sessions,
    ICredentialService credentials,
    ITokenService tokens,
    IRequestContext request,
    IDomainEventDispatcher dispatcher,
    IClock clock,
    IUnitOfWork uow,
    IOptions<TokenLifetimeOptions> tokenOptions
)
{
    public async Task<Result<AuthTokens>> HandleAsync(LoginRequest input, CancellationToken ct)
    {
        var now = clock.UtcNow;
        var user = await FindUserAsync(input.Email, ct);

        if (user is null)
        {
            await credentials.SimulatePasswordCheckAsync(ct);   // same timing as a real check
            return await FailAsync(null, now, ct);
        }

        var check = await credentials.CheckPasswordAsync(user.Id, input.Password ?? string.Empty, ct);

        // The owner gets one lockout email, when this attempt triggers the lock
        if (check == PasswordCheck.NowLockedOut)
            await dispatcher.DispatchAsync([new AccountLocked(GuidV7.New(), now, user.Id)], ct);

        // One generic failure for wrong password, locked, deactivated, or invited
        if (check != PasswordCheck.Success || !user.CanSignIn)
            return await FailAsync(user.Id, now, ct);

        var options = tokenOptions.Value;
        var refresh = tokens.CreateRefreshToken();

        var session = Session.Start(user.Id, request.IpAddress, request.UserAgent, refresh.Hash, options.RefreshTokenLifetime, options.RefreshAbsoluteLifetime, now);
        sessions.Add(session);

        user.RecordLogin(session.Id, now);

        var access = tokens.CreateAccessToken(user.Id, session.Id, user.MustChangePassword);

        await uow.SaveChangesAsync(ct);

        return Result.Success(new AuthTokens(
            access.Value, access.ExpiresAt,
            refresh.RawValue, session.RefreshTokens.First().ExpiresAt,
            user.MustChangePassword
        ));
    }

    private async Task<User?> FindUserAsync(string? rawEmail, CancellationToken ct)
    {
        Email email;
        try
        {
            email = Email.Create(rawEmail);
        }
        catch (DomainException)
        {
            return null;   // a badly formed email gets the same generic failure
        }

        return await users.GetByEmailAsync(email, ct);
    }

    private async Task<Result<AuthTokens>> FailAsync(Guid? userId, DateTimeOffset now, CancellationToken ct)
    {
        await dispatcher.DispatchAsync([new LoginFailed(GuidV7.New(), now, userId)], ct);
        await uow.SaveChangesAsync(ct);   // keeps the failed-attempt counter and the audit entry
        return Result.Failure<AuthTokens>(AuthErrors.InvalidCredentials);
    }
}
