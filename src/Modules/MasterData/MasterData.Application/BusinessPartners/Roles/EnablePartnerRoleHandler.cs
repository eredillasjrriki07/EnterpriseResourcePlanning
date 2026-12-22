using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Application.BusinessPartners.Roles;

public sealed class EnablePartnerRoleHandler(IBusinessPartnerRepository partners, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid partnerId, RoleType role, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        if (partner.Roles.All(existing => existing.RoleType != role))
            throw MasterDataErrors.RoleNotFound();

        partner.AddRole(role, clock); // enables an existing role, and keeps its profile

        await uow.SaveChangesAsync(ct);
    }
}
