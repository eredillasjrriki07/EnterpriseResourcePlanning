namespace Identity.Application.Abstractions;

public interface IEmailSender
{
    Task SendInvitationAsync(string to, string displayName, string token, CancellationToken ct);
    Task SendPasswordResetAsync(string to, string displayName, string token, CancellationToken ct);
    Task SendPasswordChangedAsync(string to, string displayName, CancellationToken ct);
    Task SendAccountLockedAsync(string to, string displayName, CancellationToken ct);
}

