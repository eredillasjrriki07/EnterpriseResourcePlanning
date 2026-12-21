using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.BusinessPartners;

public sealed class PartnerRole : Entity<Guid>
{
    public Guid BusinessPartnerId { get; private set; }
    public RoleType RoleType { get; private set; }
    public RoleStatus Status { get; private set; }
    public DateTimeOffset ActivatedAt { get; private set; }
    public DateTimeOffset? DeactivatedAt { get; private set; }

    private PartnerRole() { }

    private PartnerRole(Guid businessPartnerId, RoleType roleType, DateTimeOffset now) : base(GuidV7.New())
    {
        BusinessPartnerId = businessPartnerId;
        RoleType = roleType;
        Status = RoleStatus.Enabled;
        ActivatedAt = now;
    }

    internal static PartnerRole Create(Guid partnerId, RoleType type, DateTimeOffset now) => new(partnerId, type, now);

    internal void Enable(DateTimeOffset now)
    {
        Status = RoleStatus.Enabled;
        ActivatedAt = now;
        DeactivatedAt = null;
    }

    internal void Disable(DateTimeOffset now)
    {
        Status = RoleStatus.Disabled;
        DeactivatedAt = now;
    }
}