using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.Items;

/// <summary>
/// A supplier's own code for one of our items. A separate aggregate because it spans two others.
/// Application enforces: one reference per supplier+item, unique supplier+supplier item code,
/// and at most one preferred supplier per item.
/// </summary>
public sealed class SupplierItemReference : MasterDataAggregateRoot
{
    public Guid SupplierPartnerId { get; private set; }
    public Guid ItemId { get; private set; }
    public string SupplierItemCode { get; private set; } = null!;
    public string? SupplierDescription { get; private set; }
    public bool IsPreferred { get; private set; }
    public Guid? DefaultPurchaseUomId { get; private set; }
    public int? LeadTimeDays { get; private set; }

    private SupplierItemReference() { }

    private SupplierItemReference(Guid supplierPartnerId, Guid itemId, string supplierItemCode, string? supplierDescription, bool isPreferred, Guid? defaultPurchaseUomId, int? leadTimeDays, DateTimeOffset now)
        : base(GuidV7.New(), now)
    {
        SupplierPartnerId = supplierPartnerId;
        ItemId = itemId;
        Apply(supplierItemCode, supplierDescription, isPreferred, defaultPurchaseUomId, leadTimeDays);
    }

    /// <param name="supplierHasEnabledRole">From the partner directory, because the partner is another aggregate.</param>
    public static SupplierItemReference Create(Guid supplierPartnerId, bool supplierHasEnabledRole, Guid itemId, bool itemIsActive, string supplierItemCode, string? supplierDescription, bool isPreferred, Guid? defaultPurchaseUomId, int? leadTimeDays, IClock clock)
    {
        if (!supplierHasEnabledRole) throw MasterDataErrors.RoleRequired(nameof(RoleType.Supplier));
        if (!itemIsActive) throw MasterDataErrors.ItemInactive();

        return new SupplierItemReference(
            supplierPartnerId, 
            itemId, 
            supplierItemCode, 
            supplierDescription,
            isPreferred, 
            defaultPurchaseUomId, 
            leadTimeDays, 
            clock.UtcNow
        );
    }

    public void Update(string supplierItemCode, string? supplierDescription, bool isPreferred, Guid? defaultPurchaseUomId, int? leadTimeDays, IClock clock)
    {
        Apply(supplierItemCode, supplierDescription, isPreferred, defaultPurchaseUomId, leadTimeDays);
        Touch(clock.UtcNow);
    }

    public void ClearPreferred(IClock clock)
    {
        if (!IsPreferred) return;
        IsPreferred = false;
        Touch(clock.UtcNow);
    }

    private void Apply(string code, string? description, bool isPreferred, Guid? purchaseUomId, int? leadTimeDays)
    {
        if (leadTimeDays is < 0) throw MasterDataErrors.InvalidLeadTime();

        SupplierItemCode = Guard.Text(code, "Supplier item code", 60).ToUpperInvariant();
        SupplierDescription = Guard.OptionalText(description, "Supplier description", 250);
        IsPreferred = isPreferred;
        DefaultPurchaseUomId = purchaseUomId;
        LeadTimeDays = leadTimeDays;
    }
}