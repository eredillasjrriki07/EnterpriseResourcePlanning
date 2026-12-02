using ERP.SharedKernel.Primitives;
using Identity.Domain.Exceptions;
using System.Net.Mail;

namespace Identity.Domain.Users;

public sealed class Email : ValueObject
{
    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email Create(string? input)
    {
        var value = input?.Trim().ToLowerInvariant();

        if (string.IsNullOrEmpty(value) || value.Length > 254 || !MailAddress.TryCreate(value, out var parsed) || parsed.Address != value)
            throw IdentityErrors.InvalidEmail();

        return new Email(value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
