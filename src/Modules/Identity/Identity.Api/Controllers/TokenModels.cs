using System.Text.Json.Serialization;

namespace Identity.Api.Controllers;

// Body of POST /auth/refresh for clients that don't use the cookie
public sealed record RefreshRequest(string? RefreshToken);

// What login and refresh return. In the cookie flow the refresh token is NOT in the body.
public sealed record TokenResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    bool MustChangePassword,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? RefreshToken,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DateTimeOffset? RefreshTokenExpiresAt
);