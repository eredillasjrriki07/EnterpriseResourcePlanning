using Identity.Api.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Threading.RateLimiting;

namespace Identity.Api.RateLimiting;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddIdentityRateLimiting(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<IdentityRateLimitOptions>(configuration.GetSection(IdentityRateLimitOptions.SectionName));
        services.AddSingleton<ForgotPasswordRateLimiter>();

        services.AddRateLimiter(_ => { });   // registers the rate limiter services

        // Configured here because it needs the strongly typed settings
        services.AddOptions<RateLimiterOptions>()
            .Configure<IOptions<IdentityRateLimitOptions>>((options, limits) =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy(RateLimitPolicies.Login, http => PerIpPerMinute(http, limits.Value.LoginPerMinutePerIp));

                options.AddPolicy(RateLimitPolicies.Refresh, http => PerIpPerMinute(http, limits.Value.RefreshPerMinutePerIp));

                options.OnRejected = WriteRejectedAsync;
            });

        return services;
    }

    private static RateLimitPartition<string> PerIpPerMinute(HttpContext http, int permitLimit) =>
        RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }
        );

    // 429 with Retry-After, in the common error format
    private static async ValueTask WriteRejectedAsync(OnRejectedContext context, CancellationToken ct)
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
        }

        await ProblemResponses.WriteAsync(
            context.HttpContext,
            StatusCodes.Status429TooManyRequests,
            "rate_limit.exceeded",
            "Too many requests. Try again later.",
            ct: ct
        );
    }
}