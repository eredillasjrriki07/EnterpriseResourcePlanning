using Identity.Contracts;
using MasterData.Application.Common;
using MasterData.Contracts.Permissions;
using MasterData.Domain.Common;

namespace MasterData.Application.Attachments;

// The attachment permissions are not enough: the caller must also be allowed to see the parent record (spec 4.8)
public sealed class AttachmentAccess(ICurrentActor actor)
{
    public void EnsureCanSeeOwner(AttachmentOwnerType ownerType) =>
        actor.Require(ownerType == AttachmentOwnerType.Item
            ? MasterDataPermissions.ItemsView
            : MasterDataPermissions.BusinessPartnersView);
}
