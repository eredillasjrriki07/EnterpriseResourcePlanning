using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners;

public sealed class ReactivateBusinessPartnerHandler(
    IBusinessPartnerRepository partners,
    BusinessPartnerBuilder builder,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid partnerId, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partner.Reactivate(clock);
        await builder.EnsureIdentifiersFreeAsync(partner, ct); // someone else may have taken one meanwhile

        await uow.SaveChangesAsync(ct);
    }
}
