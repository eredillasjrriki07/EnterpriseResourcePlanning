using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;
using MasterData.Domain.BusinessPartners;

namespace MasterData.Application.BusinessPartners;

public sealed class UpdateBusinessPartnerHandler(
    IBusinessPartnerRepository partners,
    UsageGuard usage,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid partnerId, UpdateBusinessPartnerRequest input, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partners.SetExpectedVersion(partner, input.Version); // 409 if someone else changed it meanwhile

        await ChangeCodeAsync(partner, input.PartnerCode, ct);
        partner.UpdateDetails(input.LegalName, input.DisplayName, input.Notes, input.ExternalReference, clock);

        await uow.SaveChangesAsync(ct);
    }

    private async Task ChangeCodeAsync(BusinessPartner partner, string? requested, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(requested))
            return;

        var code = PartnerCode.Create(requested);
        if (code == partner.PartnerCode)
            return;

        if (await partners.CodeExistsAsync(code.Value, ct))
            throw ApplicationErrors.PartnerCodeTaken();

        var isReferenced = await usage.HasAnyReferencesAsync(MasterDataRecordType.BusinessPartner, partner.Id, ct);
        partner.ChangeCode(code, isReferenced, clock);
    }
}
