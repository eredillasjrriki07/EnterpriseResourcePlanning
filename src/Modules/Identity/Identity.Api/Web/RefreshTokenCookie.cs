using Microsoft.AspNetCore.Http;

namespace Identity.Api.Web;

internal static class RefreshTokenCookie
{
    public const string Name = "refresh_token";

    // The browser only sends this cookie to the auth endpoints, never to the rest of the API
    private const string CookiePath = "/api/v1/auth";

    public static string? Read(HttpRequest request) =>
        request.Cookies.TryGetValue(Name, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : null;

    public static void Write(HttpResponse response, string refreshToken, DateTimeOffset expiresAt) =>
        response.Cookies.Append(Name, refreshToken, Options(expiresAt));

    // Deleting a cookie only works with the same path it was created with
    public static void Clear(HttpResponse response) =>
        response.Cookies.Delete(Name, Options(expiresAt: null));

    private static CookieOptions Options(DateTimeOffset? expiresAt) => new()
    {
        HttpOnly = true,                  // JavaScript can't read it
        Secure = true,                    // sent over HTTPS only
        SameSite = SameSiteMode.Strict,   // never sent on requests that start from another site
        Path = CookiePath,
        IsEssential = true,
        Expires = expiresAt
    };
}