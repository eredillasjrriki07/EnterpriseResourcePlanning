using Identity.Api.Web;
using Identity.Application.Abstractions;
using Identity.Application.Options;
using Identity.Infrastructure.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Api.Authentication;

public static class IdentityAuthenticationExtensions
{
    public static IServiceCollection AddIdentityAuthentication(this IServiceCollection services)
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        // Configured here, and not inside AddJwtBearer, because it needs services (the signing key)
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<JwtKeys, IOptions<TokenLifetimeOptions>>((options, keys, tokenOptions) =>
            {
                // Keep claim names as they are in the token: "sub" and "sid", not long .NET names
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = tokenOptions.Value.Issuer,

                    ValidateAudience = true,
                    ValidAudience = tokenOptions.Value.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = keys.SigningKey,
                    ValidAlgorithms = [SecurityAlgorithms.EcdsaSha256],   // ES256 only

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = OnTokenValidated,
                    OnChallenge = OnChallenge
                };
            });

        return services;
    }

    // The token is genuine and not expired. Now check what changed after it was issued.
    private static Task OnTokenValidated(TokenValidatedContext context)
    {
        var principal = context.Principal;

        if (!Guid.TryParse(principal?.FindFirst("sub")?.Value, out var userId) ||
            !Guid.TryParse(principal?.FindFirst("sid")?.Value, out var sessionId))
        {
            context.Fail("The token has no valid user or session.");
            return Task.CompletedTask;
        }

        var revocations = context.HttpContext.RequestServices.GetRequiredService<IRevocationCache>();

        // A deactivation or a logout takes effect now, not when the 15 minutes run out
        if (revocations.IsUserDeactivated(userId) || revocations.IsSessionRevoked(sessionId))
            context.Fail("The user was deactivated or the session was revoked.");

        return Task.CompletedTask;
    }

    // 401: no token, an expired token, or a rejected token. The client tries one refresh.
    private static async Task OnChallenge(JwtBearerChallengeContext context)
    {
        context.HandleResponse();   // we write the answer ourselves, in the common error format

        context.Response.Headers.WWWAuthenticate = "Bearer";

        await ProblemResponses.WriteAsync(
            context.HttpContext,
            StatusCodes.Status401Unauthorized,
            "auth.unauthorized",
            "Authentication is required, or the token has expired."
        );
    }
}