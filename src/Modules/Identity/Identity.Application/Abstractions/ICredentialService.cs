namespace Identity.Application.Abstractions;

public enum PasswordCheck
{
    Success,
    WrongPassword,
    LockedOut, // was already locked
    NowLockedOut // this failed attempt triggered the lock (send the lockout email once)
}

public interface ICredentialService
{
    Task CreateAsync(Guid userId, CancellationToken ct); // empty credential row
    Task SetPasswordAsync(Guid userId, string newPassword, CancellationToken ct); // hash + rotate security stamp
    Task<PasswordCheck> CheckPasswordAsync(Guid userId, string password, CancellationToken ct);
    Task SimulatePasswordCheckAsync(CancellationToken ct); // dummy hash for unknown emails (equal timing)
    Task UnlockAsync(Guid userId, CancellationToken ct); // admin unlock
}