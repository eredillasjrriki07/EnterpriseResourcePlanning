using ERP.SharedKernel.Primitives;
using Identity.Domain.Exceptions;

namespace Identity.Domain.Scopes;

public sealed class Scope : ValueObject
{
    public const string GlobalType = "Global";

    public static readonly Scope Global = new(GlobalType, null);

    public string Type { get; }
    public Guid? Id { get; }
    public bool IsGlobal => Id is null;

    private Scope(string type, Guid? id)
    {
        Type = type;
        Id = id;
    }

    public static Scope For(string type, Guid id)
    {
        var trimmed = type?.Trim();

        if (string.IsNullOrWhiteSpace(trimmed) || trimmed == GlobalType || id == Guid.Empty)
            throw IdentityErrors.InvalidScope();

        return new Scope(trimmed, id);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        yield return Id;
    }
}
