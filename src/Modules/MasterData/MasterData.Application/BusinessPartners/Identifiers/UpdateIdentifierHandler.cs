using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Identifiers;

public sealed class UpdateIdentifierHandler(
    IBusinessPartnerRepository partners,
    BusinessPartnerBuilder builder,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid partnerId, Guid identifierId, UpdateIdentifierRequest input, CancellationToken ct)
    {
        if (input.Identifier is null)
            throw ValidationException.ForField("identifier", "This field is required.");

        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partners.SetExpectedVersion(partner, input.Version);
        partner.UpdateIdentifier(identifierId, input.Identifier.ToData(), clock);
        await builder.EnsureIdentifiersFreeAsync(partner, ct); // only for types configured as unique

        await uow.SaveChangesAsync(ct);
    }
}
