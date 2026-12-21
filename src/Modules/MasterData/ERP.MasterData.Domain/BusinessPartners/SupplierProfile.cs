using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.BusinessPartners;

/// <summary>Supplier projection of a partner. No payment terms or bank accounts (Finance owns those).</summary>
public sealed class SupplierProfile : Entity<Guid>
{
    public Guid BusinessPartnerId { get; private set; }
    public Guid? DefaultRemitToAddressId { get; private set; }
    public Guid? DefaultOrderAddressId { get; private set; }
    public string? Classification { get; private set; }

    private SupplierProfile() { }

    private SupplierProfile(Guid businessPartnerId) : base(GuidV7.New()) => BusinessPartnerId = businessPartnerId;

    internal static SupplierProfile Create(Guid partnerId) => new(partnerId);

    internal void Update(Guid? remitTo, Guid? orderAddress, string? classification)
    {
        DefaultRemitToAddressId = remitTo;
        DefaultOrderAddressId = orderAddress;
        Classification = Guard.OptionalText(classification, "Classification", 100);
    }

    internal void ClearAddress(Guid addressId)
    {
        if (DefaultRemitToAddressId == addressId) DefaultRemitToAddressId = null;
        if (DefaultOrderAddressId == addressId) DefaultOrderAddressId = null;
    }

    internal bool References(Guid addressId) => DefaultRemitToAddressId == addressId || DefaultOrderAddressId == addressId;
}