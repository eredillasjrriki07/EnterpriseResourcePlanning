using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Options;
using Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Identity.Infrastructure.Credentials;

public sealed class CredentialService(
    IdentityDbContext db,
    IPasswordHasher<CredentialRecord> hasher,
    IOptions<LockoutPolicyOptions> lockoutOptions,
    IClock clock
) : ICredentialService
{
    // A made-up credential and a hash of a made-up password, used to spend the same time
    // as a real check. The hash is computed once, the first time it is needed.
    private static readonly CredentialRecord Dummy = new();
    private static string? _dummyHash;

    private string DummyHash => _dummyHash ??= hasher.HashPassword(Dummy, "dummy-password-for-timing");

    // No SaveChanges in any method here: the unit of work saves everything in one transaction.

    public Task CreateAsync(Guid userId, CancellationToken ct)
    {
        db.Credentials.Add(new CredentialRecord { Id = userId });
        return Task.CompletedTask;
    }

    public async Task SetPasswordAsync(Guid userId, string newPassword, CancellationToken ct)
    {
        var record = await GetRecordAsync(userId, ct);

        record.PasswordHash = hasher.HashPassword(record, newPassword);
        record.SecurityStamp = Guid.NewGuid().ToString("N");   // anything tied to the old password stops working
        record.AccessFailedCount = 0;
        record.LockoutEnd = null;
    }

    public async Task<PasswordCheck> CheckPasswordAsync(Guid userId, string password, CancellationToken ct)
    {
        var record = await GetRecordAsync(userId, ct);
        var now = clock.UtcNow;

        if (record.LockoutEnd is { } lockedUntil && lockedUntil > now)
        {
            SpendCheckTime(password);   // a locked account must not answer faster than the others
            return PasswordCheck.LockedOut;
        }

        if (Verify(record, password))
        {
            record.AccessFailedCount = 0;
            record.LockoutEnd = null;
            return PasswordCheck.Success;
        }

        record.AccessFailedCount++;

        var options = lockoutOptions.Value;
        if (record.AccessFailedCount >= options.MaxFailedAttempts)
        {
            record.LockoutEnd = now + options.Duration;
            record.AccessFailedCount = 0;
            return PasswordCheck.NowLockedOut;
        }

        return PasswordCheck.WrongPassword;
    }

    // For an unknown email: do the same work as a real check, then throw the result away
    public Task SimulatePasswordCheckAsync(CancellationToken ct)
    {
        SpendCheckTime("not-the-password");
        return Task.CompletedTask;
    }

    public async Task UnlockAsync(Guid userId, CancellationToken ct)
    {
        var record = await GetRecordAsync(userId, ct);

        record.AccessFailedCount = 0;
        record.LockoutEnd = null;
    }

    private bool Verify(CredentialRecord record, string password)
    {
        // An invited user has no password yet. Run a dummy check anyway, so the timing matches.
        if (record.PasswordHash is null)
        {
            SpendCheckTime(password);
            return false;
        }

        var result = hasher.VerifyHashedPassword(record, record.PasswordHash, password);

        // The hashing settings were made stronger since this hash was created: upgrade it now
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
            record.PasswordHash = hasher.HashPassword(record, password);

        return result != PasswordVerificationResult.Failed;
    }

    private void SpendCheckTime(string password) =>
        hasher.VerifyHashedPassword(Dummy, DummyHash, password);

    // FindAsync looks at rows that are already tracked first. That matters when the row was
    // added earlier in the same unit of work (the first admin) and is not in the database yet.
    private async Task<CredentialRecord> GetRecordAsync(Guid userId, CancellationToken ct) =>
        await db.Credentials.FindAsync([userId], ct)
            ?? throw new InvalidOperationException($"No credential record exists for user {userId}.");
}