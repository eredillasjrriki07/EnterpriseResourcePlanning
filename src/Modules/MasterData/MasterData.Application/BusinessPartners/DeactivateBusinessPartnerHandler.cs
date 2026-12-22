using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;

namespace MasterData.Application.BusinessPartners;

public sealed class DeactivateBusinessPartnerHandler(
    IBusinessPartnerRepository partners,
    UsageGuard usage,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid partnerId, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        await usage.EnsureNoOpenReferencesAsync(MasterDataRecordType.BusinessPartner, partnerId, ct);

        partner.Deactivate(clock);

        await uow.SaveChangesAsync(ct);
    }
}
