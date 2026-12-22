using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Addresses;

public sealed class AddAddressHandler(
    IBusinessPartnerRepository partners,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreatedResponse> HandleAsync(Guid partnerId, AddressInput input, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        var addressId = partner.AddAddress(input.ToData(), clock);

        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(addressId);
    }
}
