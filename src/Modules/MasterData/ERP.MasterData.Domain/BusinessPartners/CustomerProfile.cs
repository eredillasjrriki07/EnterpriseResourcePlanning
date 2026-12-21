using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.BusinessPartners;

/// <summary>Customer projection of a partner. Deliberately has no credit limit or receivables data (Finance owns those).</summary>
public sealed class CustomerProfile : Entity<Guid>
{
    public Guid BusinessPartnerId { get; private set; }
    public Guid? DefaultBillToAddressId { get; private set; }
    public Guid? DefaultShipToAddressId { get; private set; }
    public string? Segment { get; private set; }

    private CustomerProfile() { }

    private CustomerProfile(Guid businessPartnerId) : base(GuidV7.New()) => BusinessPartnerId = businessPartnerId;

    internal static CustomerProfile Create(Guid partnerId) => new(partnerId);

    internal void Update(Guid? billTo, Guid? shipTo, string? segment)
    {
        DefaultBillToAddressId = billTo;
        DefaultShipToAddressId = shipTo;
        Segment = Guard.OptionalText(segment, "Segment", 100);
    }

    internal void ClearAddress(Guid addressId)
    {
        if (DefaultBillToAddressId == addressId) DefaultBillToAddressId = null;
        if (DefaultShipToAddressId == addressId) DefaultShipToAddressId = null;
    }

    internal bool References(Guid addressId) => DefaultBillToAddressId == addressId || DefaultShipToAddressId == addressId;
}