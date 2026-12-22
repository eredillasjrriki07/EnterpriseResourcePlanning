using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.ContactPoints;

public sealed class AddContactPointHandler(
    IBusinessPartnerRepository partners,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreatedResponse> HandleAsync(Guid partnerId, ContactPointInput input, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        var contactPointId = partner.AddContactPoint(input.ToData(), clock);

        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(contactPointId);
    }
}
