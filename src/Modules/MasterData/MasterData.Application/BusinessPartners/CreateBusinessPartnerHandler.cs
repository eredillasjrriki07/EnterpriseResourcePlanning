using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Domain.BusinessPartners;

namespace MasterData.Application.BusinessPartners;

public sealed class CreateBusinessPartnerHandler(
    IBusinessPartnerRepository partners,
    BusinessPartnerBuilder builder,
    DuplicateFinder duplicateFinder,
    CodeGenerator codes,
    AuditTrail audit,
    IUnitOfWork uow
)
{
    public async Task<CreateBusinessPartnerResponse> HandleAsync(CreateBusinessPartnerRequest input, CancellationToken ct)
    {
        var code = PartnerCode.Create(
            await codes.NextPartnerCodeAsync(value => partners.CodeExistsAsync(value, ct), ct));

        var partner = await builder.BuildAsync(input, code, ct);
        var duplicates = await duplicateFinder.FindAsync(partner, ct);
        var reason = QueryParsing.TrimToNull(input.DuplicateOverrideReason);

        if (duplicates.Count > 0 && reason is null)
            return new CreateBusinessPartnerResponse(null, null, duplicates); // nothing saved, the user decides

        if (duplicates.Count > 0)
            audit.Record("DuplicateWarningOverridden", AuditSubjects.BusinessPartner, partner.Id,
                new { reason, candidates = duplicates.Select(duplicate => duplicate.Id) });

        partners.Add(partner);
        await uow.SaveChangesAsync(ct);

        return new CreateBusinessPartnerResponse(partner.Id, code.Value, duplicates);
    }
}
