using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Identifiers;

public sealed class RemoveIdentifierHandler(IBusinessPartnerRepository partners, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid partnerId, Guid identifierId, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partner.RemoveIdentifier(identifierId, clock);

        await uow.SaveChangesAsync(ct);
    }
}
