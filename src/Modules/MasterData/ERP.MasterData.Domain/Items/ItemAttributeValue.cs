using ERP.MasterData.Domain.Categories;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Items;

/// <summary>A typed value for one configured attribute. Kept as an entity so it can be queried and audited.</summary>
public sealed class ItemAttributeValue : Entity<Guid>
{
    public Guid ItemId { get; private set; }
    public Guid AttributeDefinitionId { get; private set; }
    public string AttributeCode { get; private set; } = null!;
    public AttributeValue Value { get; private set; } = null!;

    private ItemAttributeValue() { }

    private ItemAttributeValue(Guid itemId, Guid definitionId, string attributeCode, AttributeValue value) : base(GuidV7.New())
    {
        ItemId = itemId;
        AttributeDefinitionId = definitionId;
        AttributeCode = attributeCode;
        Value = value;
    }

    internal static ItemAttributeValue Create(Guid itemId, AttributeDefinition def, AttributeValue value) =>
        new(itemId, def.Id, def.Code, value);

    internal void Replace(AttributeValue value) => Value = value;
}