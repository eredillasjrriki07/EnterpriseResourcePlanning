using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.UsageChecks;
using MasterData.Domain.Common;

namespace MasterData.Application.BusinessPartners.Roles;

public sealed class DisablePartnerRoleHandler(
    IBusinessPartnerRepository partners,
    UsageGuard usage,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid partnerId, RoleType role, CancellationToken ct)
    {
        var partner = await partners.GetByIdAsync(partnerId, ct)
            ?? throw ApplicationErrors.PartnerNotFound();

        var recordType = role == RoleType.Customer
            ? MasterDataRecordType.CustomerRole
            : MasterDataRecordType.SupplierRole;

        await usage.EnsureNoOpenReferencesAsync(recordType, partnerId, ct);

        partner.DisableRole(role, clock);

        await uow.SaveChangesAsync(ct);
    }
}
