namespace Identity.Application.Abstractions;

public interface IPasswordPolicy
{
    // Empty list = password is fine.
    // Rules: 12-128 characters, not a common password, not the user's own email.
    IReadOnlyList<string> Validate(string password, string email);
}