using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.BusinessPartners.Roles;

public sealed class AddPartnerRoleHandler(IBusinessPartnerRepository partners, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid partnerId, RoleType role, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        // Re-enabling a disabled role has its own permission, so it goes through EnablePartnerRoleHandler
        if (partner.Roles.Any(existing => existing.RoleType == role))
            throw ApplicationErrors.RoleAlreadyExists();

        partner.AddRole(role, clock);

        await uow.SaveChangesAsync(ct);
    }
}
