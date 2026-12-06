using Identity.Application.Abstractions;
using Identity.Application.Options;
using Microsoft.Extensions.Options;

namespace Identity.Infrastructure.Credentials;

public sealed class PasswordPolicy(IOptions<PasswordPolicyOptions> options) : IPasswordPolicy
{
    // A starter list of very common passwords of 12 or more characters (shorter ones fail the length rule).
    // For real use, load a larger list from an embedded file.
    private static readonly HashSet<string> CommonPasswords = new(StringComparer.OrdinalIgnoreCase)
    {
        "password1234", "password12345", "passwordpassword", "password@1234", "p@ssw0rd1234",
        "123456789012", "1234567890123", "1q2w3e4r5t6y", "zaq12wsxcde3", "abcdefghijkl",
        "qwertyuiop12", "qwertyuiopasdf", "qwerty123456", "iloveyou1234", "letmein123456",
        "welcome12345", "changeme1234", "admin123456789", "adminadminadmin", "administrator",
        "masterpassword", "trustno1trustno1", "monkey123456", "dragon123456", "football1234",
        "baseball1234", "sunshine1234", "princess1234", "superman1234", "company123456",
        "corporate1234", "erp123456789", "erppassword", "erpadmin1234"
    };

    // Rules: 12-128 characters, no composition rules, not a common password, not the user's own email
    public IReadOnlyList<string> Validate(string password, string email)
    {
        var settings = options.Value;
        var problems = new List<string>();

        if (string.IsNullOrEmpty(password) || password.Length < settings.MinLength)
            problems.Add($"Must be at least {settings.MinLength} characters.");
        else if (password.Length > settings.MaxLength)
            problems.Add($"Must be at most {settings.MaxLength} characters.");

        if (!string.IsNullOrEmpty(password))
        {
            if (CommonPasswords.Contains(password.Trim()))
                problems.Add("Is too common. Choose something less predictable.");

            if (!string.IsNullOrWhiteSpace(email) &&
                password.Contains(email, StringComparison.OrdinalIgnoreCase))
                problems.Add("Must not contain your email address.");
        }

        return problems;
    }
}