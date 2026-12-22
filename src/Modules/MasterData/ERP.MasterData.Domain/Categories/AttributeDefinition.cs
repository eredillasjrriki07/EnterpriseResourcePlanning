using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;
using System.Globalization;

namespace MasterData.Domain.Categories;

public sealed class AttributeLookupValue : Entity<Guid>
{
    public Guid AttributeDefinitionId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Label { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsActive { get; internal set; }

    private AttributeLookupValue() { }

    internal AttributeLookupValue(Guid attributeDefinitionId, string code, string label, int sortOrder) : base(GuidV7.New())
    {
        AttributeDefinitionId = attributeDefinitionId;
        Code = Guard.Code(code, "Lookup code", 50);
        Label = Guard.Text(label, "Lookup label", 150);
        SortOrder = sortOrder;
        IsActive = true;
    }

    internal void Relabel(string label, int sortOrder)
    {
        Label = Guard.Text(label, "Lookup label", 150);
        SortOrder = sortOrder;
    }
}

/// <summary>
/// A configurable, typed attribute (spec 4.9), not free-form JSON. The definition decides how a raw
/// value is parsed and validated, and which categories it applies to (none listed = all).
/// </summary>
public sealed class AttributeDefinition : MasterDataAggregateRoot
{
    public string Code { get; private set; } = null!;
    public string Label { get; private set; } = null!;
    public AttributeDataType DataType { get; private set; }
    public bool IsRequired { get; private set; }
    public ActiveStatus Status { get; private set; }

    public IReadOnlyCollection<AttributeLookupValue> AllowedValues => _allowedValues.AsReadOnly();
    public IReadOnlyCollection<Guid> ApplicableCategoryIds => _applicableCategoryIds.AsReadOnly();

    private readonly List<AttributeLookupValue> _allowedValues = [];
    private readonly List<Guid> _applicableCategoryIds = [];

    private AttributeDefinition() { }

    private AttributeDefinition(string code, string label, AttributeDataType type, bool isRequired, DateTimeOffset now)
        : base(GuidV7.New(), now)
    {
        Code = code;
        Label = label;
        DataType = type;
        IsRequired = isRequired;
        Status = ActiveStatus.Active;
    }

    public static AttributeDefinition Create(string code, string label, AttributeDataType type, bool isRequired, IEnumerable<Guid>? applicableCategoryIds, IClock clock)
    {
        var def = new AttributeDefinition(
            Guard.Code(code, "Attribute code", 50), 
            Guard.Text(label, "Attribute label", 150),
            type, 
            isRequired, 
            clock.UtcNow
        );
        if (applicableCategoryIds is not null) def._applicableCategoryIds.AddRange(applicableCategoryIds.Distinct());
        return def;
    }

    /// <summary>The data type is fixed after creation because existing values depend on it.</summary>
    public void Update(string label, bool isRequired, IEnumerable<Guid>? applicableCategoryIds, IClock clock)
    {
        Label = Guard.Text(label, "Attribute label", 150);
        IsRequired = isRequired;
        _applicableCategoryIds.Clear();
        if (applicableCategoryIds is not null) _applicableCategoryIds.AddRange(applicableCategoryIds.Distinct());
        Touch(clock.UtcNow);
    }

    public void Deactivate(IClock clock) { Status = ActiveStatus.Inactive; Touch(clock.UtcNow); }
    public void Reactivate(IClock clock) { Status = ActiveStatus.Active; Touch(clock.UtcNow); }

    public void AddAllowedValue(string code, string label, int sortOrder, IClock clock)
    {
        if (DataType != AttributeDataType.Lookup) throw MasterDataErrors.AttributeNotLookup();
        var normalized = Guard.Code(code, "Lookup code", 50);
        if (_allowedValues.Any(v => v.Code == normalized)) throw MasterDataErrors.AttributeLookupValueDuplicate();

        _allowedValues.Add(new AttributeLookupValue(Id, normalized, label, sortOrder));
        Touch(clock.UtcNow);
    }

    public void UpdateAllowedValue(string code, string label, int sortOrder, bool isActive, IClock clock)
    {
        var value = _allowedValues.FirstOrDefault(v => v.Code == Guard.Code(code, "Lookup code", 50))
                    ?? throw MasterDataErrors.AttributeLookupValueNotFound();
        value.Relabel(label, sortOrder);
        value.IsActive = isActive;
        Touch(clock.UtcNow);
    }

    /// <param name="categoryPathIds">The item's primary category plus all of its ancestors.</param>
    public bool AppliesTo(IReadOnlyCollection<Guid> categoryPathIds) =>
        _applicableCategoryIds.Count == 0 || _applicableCategoryIds.Any(categoryPathIds.Contains);

    /// <summary>Parses a raw string (API or CSV input) into a typed value, or throws a field-specific error.</summary>
    public AttributeValue Parse(string? raw)
    {
        if (Status != ActiveStatus.Active) throw MasterDataErrors.AttributeInactive();
        var v = raw?.Trim();
        if (string.IsNullOrEmpty(v)) throw MasterDataErrors.AttributeValueInvalid(Code, "a value is required.");

        switch (DataType)
        {
            case AttributeDataType.Text:
                if (v.Length > 500) throw MasterDataErrors.AttributeValueInvalid(Code, "text is limited to 500 characters.");
                return AttributeValue.FromText(v);

            case AttributeDataType.Number:
                if (!decimal.TryParse(v, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
                    throw MasterDataErrors.AttributeValueInvalid(Code, "not a valid number.");
                return AttributeValue.FromNumber(number);

            case AttributeDataType.Boolean:
                if (!bool.TryParse(v, out var flag))
                    throw MasterDataErrors.AttributeValueInvalid(Code, "use true or false.");
                return AttributeValue.FromBoolean(flag);

            case AttributeDataType.Date:
                if (!DateOnly.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                    throw MasterDataErrors.AttributeValueInvalid(Code, "use the format yyyy-MM-dd.");
                return AttributeValue.FromDate(date);

            default:
                var key = v.ToUpperInvariant();
                if (!_allowedValues.Any(a => a.IsActive && a.Code == key))
                    throw MasterDataErrors.AttributeValueInvalid(Code, "not an allowed value.");
                return AttributeValue.FromLookup(key);
        }
    }
}