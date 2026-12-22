using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Roles;

public sealed class UpdateSupplierProfileHandler(IBusinessPartnerRepository partners, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid partnerId, UpdateSupplierProfileRequest input, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partners.SetExpectedVersion(partner, input.Version);
        partner.UpdateSupplierProfile(input.DefaultRemitToAddressId, input.DefaultOrderAddressId, input.Classification, clock);

        await uow.SaveChangesAsync(ct);
    }
}
