namespace Identity.Infrastructure.Emails;

public sealed class SmtpOptions
{
    public const string SectionName = "Identity:Smtp";

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1025;          // Mailpit and smtp4dev defaults
    public bool UseSsl { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string FromAddress { get; set; } = "no-reply@erp.local";
    public string FromName { get; set; } = "ERP";
}