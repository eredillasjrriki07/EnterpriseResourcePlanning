using ERP.SharedKernel.Primitives;
using Identity.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Identity.Domain.Roles;

public sealed partial class PermissionCode : ValueObject
{
    public string Value { get; }

    private PermissionCode(string value) => Value = value;

    public static PermissionCode Create(string? input)
    {
        var value = input?.Trim();

        if (string.IsNullOrEmpty(value) || value.Length > 100 || !Pattern().IsMatch(value))
            throw IdentityErrors.InvalidPermissionCode(input ?? string.Empty);

        return new PermissionCode(value);
    }

    // lowercase segments joined by dots, hyphens allowed inside a segment
    [GeneratedRegex(@"^[a-z][a-z0-9-]*(\.[a-z][a-z0-9-]*){2}$")]
    private static partial Regex Pattern();

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
