using ERP.MasterData.Domain.Common;
using ERP.MasterData.Domain.Errors;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Items;

/// <summary>
/// Item-specific packaging conversion, e.g. 1 CASE = 12 EA for this item only.
/// Generic conversions live in UomConversion. Item conversions take precedence for the item.
/// </summary>
public sealed class ItemUomConversion : Entity<Guid>
{
    public Guid ItemId { get; private set; }
    public Guid FromUomId { get; private set; }
    public Guid ToUomId { get; private set; }
    public decimal Numerator { get; private set; }
    public decimal Denominator { get; private set; }
    public string? Label { get; private set; }

    private ItemUomConversion() { }

    private ItemUomConversion(Guid itemId, Guid fromUomId, Guid toUomId, decimal numerator, decimal denominator, string? label)
        : base(GuidV7.New())
    {
        if (fromUomId == toUomId) throw MasterDataErrors.UomConversionSameUnit();
        if (numerator <= 0 || denominator <= 0) throw MasterDataErrors.InvalidFactor();

        ItemId = itemId;
        FromUomId = fromUomId;
        ToUomId = toUomId;
        Numerator = numerator;
        Denominator = denominator;
        Label = Guard.OptionalText(label, "Label", 100);
    }

    internal static ItemUomConversion Create(Guid itemId, Guid from, Guid to, decimal n, decimal d, string? label) =>
        new(itemId, from, to, n, d, label);

    internal bool Connects(Guid a, Guid b) =>
        (FromUomId == a && ToUomId == b) || (FromUomId == b && ToUomId == a);
}
