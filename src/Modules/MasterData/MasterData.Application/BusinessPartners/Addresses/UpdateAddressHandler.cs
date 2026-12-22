using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Addresses;

public sealed class UpdateAddressHandler(
    IBusinessPartnerRepository partners,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid partnerId, Guid addressId, UpdateAddressRequest input, CancellationToken ct)
    {
        if (input.Address is null)
            throw ValidationException.ForField("address", "This field is required.");

        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        partners.SetExpectedVersion(partner, input.Version);
        partner.UpdateAddress(addressId, input.Address.ToData(), clock);

        await uow.SaveChangesAsync(ct);
    }
}
