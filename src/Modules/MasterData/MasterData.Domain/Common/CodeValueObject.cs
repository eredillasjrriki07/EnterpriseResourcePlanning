using ERP.SharedKernel.Primitives;

namespace MasterData.Domain.Common;

public abstract class CodeValueObject : ValueObject
{
    protected CodeValueObject(string value) => Value = value;

    public string Value { get; }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    // Without these, == would ask if both are the same object, and not if both hold the same code
    public static bool operator ==(CodeValueObject? left, CodeValueObject? right) => Equals(left, right);

    public static bool operator !=(CodeValueObject? left, CodeValueObject? right) => !Equals(left, right);

    public override bool Equals(object? obj) => base.Equals(obj);

    public override int GetHashCode() => base.GetHashCode();

    public override string ToString() => Value;
}