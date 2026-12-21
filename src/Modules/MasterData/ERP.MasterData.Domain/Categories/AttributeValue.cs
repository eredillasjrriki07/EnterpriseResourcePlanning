using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Categories;

/// <summary>A typed value. Exactly one slot is filled, matching the definition's data type.</summary>
public sealed class AttributeValue : ValueObject
{
    public string? Text { get; }
    public decimal? Number { get; }
    public bool? Boolean { get; }
    public DateOnly? Date { get; }
    public string? LookupCode { get; }

    private AttributeValue() { }

    private AttributeValue(string? text, decimal? number, bool? boolean, DateOnly? date, string? lookup)
    {
        Text = text;
        Number = number;
        Boolean = boolean;
        Date = date;
        LookupCode = lookup;
    }

    public static AttributeValue FromText(string v) => new(v, null, null, null, null);
    public static AttributeValue FromNumber(decimal v) => new(null, v, null, null, null);
    public static AttributeValue FromBoolean(bool v) => new(null, null, v, null, null);
    public static AttributeValue FromDate(DateOnly v) => new(null, null, null, v, null);
    public static AttributeValue FromLookup(string v) => new(null, null, null, null, v);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Text;
        yield return Number;
        yield return Boolean;
        yield return Date;
        yield return LookupCode;
    }
}