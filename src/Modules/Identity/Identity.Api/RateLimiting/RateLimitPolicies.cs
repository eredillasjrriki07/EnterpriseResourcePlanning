namespace Identity.Api.RateLimiting;

// Used as [EnableRateLimiting(RateLimitPolicies.Login)] on the controller actions
public static class RateLimitPolicies
{
    public const string Login = "identity-login";
    public const string Refresh = "identity-refresh";
}