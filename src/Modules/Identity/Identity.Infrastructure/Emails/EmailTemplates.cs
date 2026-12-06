using System.Net;

namespace Identity.Infrastructure.Emails;

internal sealed record EmailContent(string Subject, string Html, string Text);

internal static class EmailTemplates
{
    public static EmailContent Invitation(string name, string link, string validFor) => new(
        "You're invited to the ERP",
        Html(name,
            "<p>An administrator created an account for you.</p>" +
            $"<p><a href=\"{Encode(link)}\">Set your password</a></p>" +
            $"<p>The link works once and expires in {Encode(validFor)}.</p>"),
        $"Hello {name},\n\nAn administrator created an account for you.\n\n" +
        $"Set your password: {link}\n\nThe link works once and expires in {validFor}.");

    public static EmailContent PasswordReset(string name, string link, string validFor) => new(
        "Reset your ERP password",
        Html(name,
            "<p>We received a request to reset your password.</p>" +
            $"<p><a href=\"{Encode(link)}\">Choose a new password</a></p>" +
            $"<p>The link works once and expires in {Encode(validFor)}. " +
            "If you didn't ask for this, you can ignore this email.</p>"),
        $"Hello {name},\n\nWe received a request to reset your password.\n\n" +
        $"Choose a new password: {link}\n\nThe link works once and expires in {validFor}. " +
        "If you didn't ask for this, you can ignore this email.");

    public static EmailContent PasswordChanged(string name) => new(
        "Your ERP password was changed",
        Html(name,
            "<p>Your password was just changed, and you were signed out of your other sessions.</p>" +
            "<p>If this wasn't you, contact an administrator right away.</p>"),
        $"Hello {name},\n\nYour password was just changed, and you were signed out of your other sessions.\n\n" +
        "If this wasn't you, contact an administrator right away.");

    public static EmailContent AccountLocked(string name, string lockedFor) => new(
        "Your ERP account was locked",
        Html(name,
            "<p>Your account was locked after too many failed sign-in attempts.</p>" +
            $"<p>It unlocks by itself after {Encode(lockedFor)}, or an administrator can unlock it.</p>" +
            "<p>If this wasn't you, change your password after you can sign in again.</p>"),
        $"Hello {name},\n\nYour account was locked after too many failed sign-in attempts.\n\n" +
        $"It unlocks by itself after {lockedFor}, or an administrator can unlock it.\n\n" +
        "If this wasn't you, change your password after you can sign in again.");

    private static string Html(string name, string body) =>
        $"<div style=\"font-family:sans-serif;font-size:14px\"><p>Hello {Encode(name)},</p>{body}</div>";

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}