using Identity.Application.Abstractions;
using Identity.Application.Options;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Identity.Infrastructure.Emails;

public sealed class SmtpEmailSender(
    IOptions<SmtpOptions> smtp,
    IOptions<OneTimeLinkOptions> links,
    IOptions<LockoutPolicyOptions> lockout) : IEmailSender
{
    // The pages of the frontend that the links open. The frontend must serve these paths.
    private const string AcceptInvitationPath = "/accept-invitation";
    private const string ResetPasswordPath = "/reset-password";

    public Task SendInvitationAsync(string to, string displayName, string token, CancellationToken ct)
    {
        // The address goes in the link too, so the welcome page can show who is being activated
        var link = BuildLink(AcceptInvitationPath, token, email: to);
        var content = EmailTemplates.Invitation(displayName, link, Describe(links.Value.InvitationLifetime));
        return SendAsync(to, displayName, content, ct);
    }

    public Task SendPasswordResetAsync(string to, string displayName, string token, CancellationToken ct)
    {
        var link = BuildLink(ResetPasswordPath, token);
        var content = EmailTemplates.PasswordReset(displayName, link, Describe(links.Value.PasswordResetLifetime));
        return SendAsync(to, displayName, content, ct);
    }

    public Task SendPasswordChangedAsync(string to, string displayName, CancellationToken ct) =>
        SendAsync(to, displayName, EmailTemplates.PasswordChanged(displayName), ct);

    public Task SendAccountLockedAsync(string to, string displayName, CancellationToken ct) =>
        SendAsync(to, displayName, EmailTemplates.AccountLocked(displayName, Describe(lockout.Value.Duration)), ct);

    private string BuildLink(string path, string token, string? email = null)
    {
        var link = $"{links.Value.FrontendBaseUrl.TrimEnd('/')}{path}?token={Uri.EscapeDataString(token)}";

        return email is null ? link : $"{link}&email={Uri.EscapeDataString(email)}";
    }

    private async Task SendAsync(string to, string toName, EmailContent content, CancellationToken ct)
    {
        var settings = smtp.Value;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.FromName, settings.FromAddress));
        message.To.Add(new MailboxAddress(toName, to));
        message.Subject = content.Subject;
        message.Body = new BodyBuilder { HtmlBody = content.Html, TextBody = content.Text }.ToMessageBody();

        using var client = new SmtpClient();

        // Auto picks the right mode for the port (465 or 587). Local test servers use no encryption.
        await client.ConnectAsync(
            settings.Host, settings.Port,
            settings.UseSsl ? SecureSocketOptions.Auto : SecureSocketOptions.None,
            ct);

        if (!string.IsNullOrEmpty(settings.Username))
            await client.AuthenticateAsync(settings.Username, settings.Password, ct);

        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);
    }

    private static string Describe(TimeSpan time) => time.TotalHours >= 1
        ? Plural((int)Math.Round(time.TotalHours), "hour")
        : Plural(Math.Max(1, (int)Math.Round(time.TotalMinutes)), "minute");

    private static string Plural(int count, string unit) => count == 1 ? $"1 {unit}" : $"{count} {unit}s";
}