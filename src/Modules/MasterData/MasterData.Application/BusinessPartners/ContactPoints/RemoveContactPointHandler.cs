using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.ContactPoints;

public sealed class RemoveContactPointHandler(IBusinessPartnerRepository partners, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid partnerId, Guid contactPointId, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partner.RemoveContactPoint(contactPointId, clock);

        await uow.SaveChangesAsync(ct);
    }
}
