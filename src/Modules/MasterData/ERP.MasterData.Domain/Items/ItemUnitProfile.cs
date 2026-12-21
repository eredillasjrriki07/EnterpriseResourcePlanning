using ERP.MasterData.Domain.Errors;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Items;

/// <summary>Base/inventory unit plus the units this item is sold and purchased in.</summary>
public sealed class ItemUnitProfile : ValueObject
{
    public Guid BaseUomId { get; }
    public Guid? SalesUomId { get; }
    public Guid? PurchaseUomId { get; }
    public IReadOnlyCollection<Guid> AllowedUomIds { get; } = [];
    
    private ItemUnitProfile() { }

    private ItemUnitProfile(Guid baseUomId, Guid? salesUomId, Guid? purchaseUomId, IReadOnlyCollection<Guid> allowed)
    {
        BaseUomId = baseUomId;
        SalesUomId = salesUomId;
        PurchaseUomId = purchaseUomId;
        AllowedUomIds = allowed;
    }

    public static ItemUnitProfile Create(Guid baseUomId, Guid? salesUomId, Guid? purchaseUomId, IEnumerable<Guid>? allowedUomIds)
    {
        if (baseUomId == Guid.Empty) throw MasterDataErrors.BaseUomRequired();

        // The base, sales and purchase units are always allowed.
        var allowed = new HashSet<Guid>(allowedUomIds ?? []) { baseUomId };
        if (salesUomId.HasValue) allowed.Add(salesUomId.Value);
        if (purchaseUomId.HasValue) allowed.Add(purchaseUomId.Value);

        return new ItemUnitProfile(baseUomId, salesUomId, purchaseUomId, allowed.Order().ToList());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return BaseUomId;
        yield return SalesUomId;
        yield return PurchaseUomId;
        foreach (var id in AllowedUomIds) yield return id;
    }
}