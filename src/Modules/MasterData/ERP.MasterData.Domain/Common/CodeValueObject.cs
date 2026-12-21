using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Common;

public abstract class CodeValueObject : ValueObject
{
    protected CodeValueObject(string value) => Value = value;

    public string Value { get; }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}