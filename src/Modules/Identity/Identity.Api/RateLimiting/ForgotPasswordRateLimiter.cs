using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;

namespace Identity.Api.RateLimiting;

public sealed class ForgotPasswordRateLimiter : IDisposable
{
    private readonly PartitionedRateLimiter<string> _limiter;

    public ForgotPasswordRateLimiter(IOptions<IdentityRateLimitOptions> options)
    {
        var limit = options.Value.ForgotPasswordPerHourPerAccount;

        _limiter = PartitionedRateLimiter.Create<string, string>(email =>
            RateLimitPartition.GetFixedWindowLimiter(email, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limit,
                Window = TimeSpan.FromHours(1),
                QueueLimit = 0
            }));
    }

    // Returns null when the request may go ahead, otherwise how long the caller must wait.
    // It limits by the email that was TYPED, whether or not the account exists, so a 429
    // never tells anyone whether an account exists.
    public TimeSpan? TryAcquire(string email)
    {
        using var lease = _limiter.AttemptAcquire(email.Trim().ToLowerInvariant());

        if (lease.IsAcquired)
            return null;

        return lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter)
            ? retryAfter
            : TimeSpan.FromHours(1);
    }

    public void Dispose() => _limiter.Dispose();
}