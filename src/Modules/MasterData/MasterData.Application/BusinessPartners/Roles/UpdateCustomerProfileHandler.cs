using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Roles;

public sealed class UpdateCustomerProfileHandler(IBusinessPartnerRepository partners, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid partnerId, UpdateCustomerProfileRequest input, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partners.SetExpectedVersion(partner, input.Version);
        partner.UpdateCustomerProfile(input.DefaultBillToAddressId, input.DefaultShipToAddressId, input.Segment, clock);

        await uow.SaveChangesAsync(ct);
    }
}
