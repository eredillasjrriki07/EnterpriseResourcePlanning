using Identity.Api.Authorization;
using Identity.Api.RateLimiting;
using Identity.Api.Web;
using Identity.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace Identity.Api.Controllers;

public sealed class AuthController : BaseApiController
{
    // POST /api/v1/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    public async Task<IActionResult> Login(
        LoginRequest request,
        [FromServices] LoginHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);
        return result.IsSuccess ? RespondWithTokens(result.Value) : Fail(result.Error);
    }

    // POST /api/v1/auth/refresh
    // Browsers send the refresh token as a cookie. Other clients send it in the body.
    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Refresh)]
    public async Task<IActionResult> Refresh(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RefreshRequest? request,
        [FromServices] RefreshHandler handler,
        CancellationToken ct)
    {
        var bodyTransport = UsesBodyTransport();
        var rawToken = bodyTransport ? request?.RefreshToken : RefreshTokenCookie.Read(Request);

        var result = await handler.HandleAsync(rawToken, ct);

        if (result.IsFailure)
        {
            if (!bodyTransport)
                RefreshTokenCookie.Clear(Response);   // the cookie is dead, so remove it

            return Fail(result.Error);
        }

        return RespondWithTokens(result.Value);
    }

    // POST /api/v1/auth/accept-invitation
    [HttpPost("accept-invitation")]
    [AllowAnonymous]
    public async Task<IActionResult> AcceptInvitation(
        AcceptInvitationRequest request,
        [FromServices] AcceptInvitationHandler handler,
        CancellationToken ct) =>
        FromResult(await handler.HandleAsync(request, ct));

    // POST /api/v1/auth/forgot-password
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordRequest request,
        [FromServices] ForgotPasswordHandler handler,
        [FromServices] ForgotPasswordRateLimiter limiter,
        CancellationToken ct)
    {
        // 3 per hour per account. It counts the email that was typed, whether or not the account exists.
        if (limiter.TryAcquire(request.Email) is { } retryAfter)
            return TooManyRequests(retryAfter);

        await handler.HandleAsync(request, ct);

        return NoContent();   // the same answer whether or not the account exists
    }

    // POST /api/v1/auth/reset-password
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordRequest request,
        [FromServices] ResetPasswordHandler handler,
        CancellationToken ct) =>
        FromResult(await handler.HandleAsync(request, ct));

    // POST /api/v1/auth/check-link   (does the link from an email still work? Nothing is used up.)
    // Body: { "purpose": "invitation" | "password-reset", "token": "..." }
    // 204 when the link is good. 400 auth.invalid_link when it is not.
    [HttpPost("check-link")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Refresh)]
    public async Task<IActionResult> CheckLink(
        CheckLinkRequest request,
        [FromServices] CheckLinkHandler handler,
        CancellationToken ct) =>
        FromResult(await handler.HandleAsync(request, ct));

    // POST /api/v1/auth/logout   (signed in. Ends the current session.)
    [HttpPost("logout")]
    [AllowWhenPasswordChangeRequired]
    public async Task<IActionResult> Logout(
        [FromServices] LogoutHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(ct);
        RefreshTokenCookie.Clear(Response);

        return NoContent();
    }

    // POST /api/v1/auth/logout-all   (signed in. Ends every session of the user.)
    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll(
        [FromServices] LogoutAllHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(ct);
        RefreshTokenCookie.Clear(Response);

        return NoContent();
    }

    // POST /api/v1/auth/change-password   (signed in. Needs the current password.)
    [HttpPost("change-password")]
    [AllowWhenPasswordChangeRequired]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request,
        [FromServices] ChangePasswordHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(request, ct);
        return NoContent();
    }

    // Non-browser clients ask for the refresh token in the body with the header "X-Token-Transport: body"
    private bool UsesBodyTransport() =>
        string.Equals(Request.Headers["X-Token-Transport"], "body", StringComparison.OrdinalIgnoreCase);

    private IActionResult RespondWithTokens(AuthTokens tokens)
    {
        if (UsesBodyTransport())
        {
            return Ok(new TokenResponse(
                tokens.AccessToken,
                tokens.AccessTokenExpiresAt,
                tokens.MustChangePassword,
                tokens.RefreshToken,
                tokens.RefreshTokenExpiresAt
            ));
        }

        // Browsers: the refresh token goes into an HttpOnly cookie, and the access token stays in the body
        RefreshTokenCookie.Write(Response, tokens.RefreshToken, tokens.RefreshTokenExpiresAt);

        return Ok(new TokenResponse(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAt,
            tokens.MustChangePassword,
            RefreshToken: null,
            RefreshTokenExpiresAt: null
        ));
    }
}