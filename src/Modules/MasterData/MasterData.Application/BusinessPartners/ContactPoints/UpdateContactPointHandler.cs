using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.ContactPoints;

public sealed class UpdateContactPointHandler(
    IBusinessPartnerRepository partners,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid partnerId, Guid contactPointId, UpdateContactPointRequest input, CancellationToken ct)
    {
        if (input.ContactPoint is null)
            throw ValidationException.ForField("contactPoint", "This field is required.");

        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partners.SetExpectedVersion(partner, input.Version);
        partner.UpdateContactPoint(contactPointId, input.ContactPoint.ToData(), clock);

        await uow.SaveChangesAsync(ct);
    }
}
