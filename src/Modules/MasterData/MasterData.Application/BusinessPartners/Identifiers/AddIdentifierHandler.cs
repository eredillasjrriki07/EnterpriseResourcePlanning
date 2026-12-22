using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Identifiers;

public sealed class AddIdentifierHandler(
    IBusinessPartnerRepository partners,
    BusinessPartnerBuilder builder,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreatedResponse> HandleAsync(Guid partnerId, IdentifierInput input, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        var identifierId = partner.AddIdentifier(input.ToData(), clock);
        await builder.EnsureIdentifiersFreeAsync(partner, ct); // only for types configured as unique

        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(identifierId);
    }
}
