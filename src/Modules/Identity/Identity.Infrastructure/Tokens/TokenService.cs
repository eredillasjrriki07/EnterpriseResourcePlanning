using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infrastructure.Tokens;

public sealed class TokenService(
    JwtKeys keys,
    IOptions<TokenLifetimeOptions> options,
    IClock clock
) : ITokenService
{
    private readonly JsonWebTokenHandler _handler = new();

    public AccessToken CreateAccessToken(Guid userId, Guid sessionId, bool passwordChangeRequired)
    {
        var settings = options.Value;
        var now = clock.UtcNow;
        var expiresAt = now + settings.AccessTokenLifetime;

        // sub, sid, jti, iss, aud, exp (and pwd_change_required when set). No permissions in the token.
        var claims = new Dictionary<string, object>
        {
            [JwtRegisteredClaimNames.Sub] = userId.ToString(),
            ["sid"] = sessionId.ToString(),
            [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N")
        };

        if (passwordChangeRequired)
            claims["pwd_change_required"] = true;

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Claims = claims,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            SigningCredentials = keys.SigningCredentials
        };

        return new AccessToken(_handler.CreateToken(descriptor), expiresAt);
    }

    public NewRefreshToken CreateRefreshToken()
    {
        // The raw value goes to the client. Only the hash is stored.
        var raw = TokenHashing.NewRandomToken();
        return new NewRefreshToken(raw, TokenHashing.Sha256Hex(raw));
    }

    public string HashRefreshToken(string rawToken) => TokenHashing.Sha256Hex(rawToken);
}