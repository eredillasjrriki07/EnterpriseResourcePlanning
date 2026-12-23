using MasterData.Contracts.Directories;
using MasterData.Domain.Common;
using MasterData.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Directories;

public sealed class BusinessPartnerDirectory(MasterDataDbContext db) : IBusinessPartnerDirectory
{
    public async Task<BusinessPartnerSummary?> GetAsync(Guid partnerId, CancellationToken ct) =>
        (await GetManyAsync([partnerId], ct)).GetValueOrDefault(partnerId);

    public async Task<IReadOnlyDictionary<Guid, BusinessPartnerSummary>> GetManyAsync(
        IEnumerable<Guid> partnerIds, CancellationToken ct)
    {
        var ids = partnerIds.Distinct().ToList();

        if (ids.Count == 0)
            return new Dictionary<Guid, BusinessPartnerSummary>();

        var rows = await db.BusinessPartners
            .AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .Select(p => new
            {
                p.Id,
                Code = p.PartnerCode.Value,
                p.DisplayName,
                p.PartyType,
                p.Status,
                Roles = p.Roles.Where(r => r.Status == RoleStatus.Enabled).Select(r => r.RoleType).ToList()
            })
            .ToListAsync(ct);

        return rows.ToDictionary(
            row => row.Id,
            row => new BusinessPartnerSummary(
                row.Id,
                row.Code,
                row.DisplayName,
                row.PartyType == PartyType.Person ? PartnerKind.Person : PartnerKind.Organization,
                row.Status == PartyStatus.Active,
                row.Roles.Select(ToContract).ToList()));
    }

    public async Task<IReadOnlyList<PartnerAddress>> GetAddressesAsync(Guid partnerId, DateOnly asOf, CancellationToken ct)
    {
        var addresses = await db.BusinessPartners
            .AsNoTracking()
            .Where(p => p.Id == partnerId)
            .SelectMany(p => p.Addresses)
            .Where(a => (a.ValidFrom == null || a.ValidFrom <= asOf) && (a.ValidTo == null || a.ValidTo >= asOf))
            .ToListAsync(ct);

        return addresses
            .OrderBy(a => a.Type)
            .ThenByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .Select(a => new PartnerAddress(
                a.Id, ToContract(a.Type), a.Addressee, a.Line1, a.Line2, a.Line3, a.City,
                a.AdminArea, a.PostalCode, a.CountryCode, a.DeliveryInstructions, a.IsDefault))
            .ToList();
    }

    private static PartnerRoleKind ToContract(RoleType role) => role switch
    {
        RoleType.Customer => PartnerRoleKind.Customer,
        RoleType.Supplier => PartnerRoleKind.Supplier,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };

    private static PartnerAddressKind ToContract(AddressType type) => type switch
    {
        AddressType.Registered => PartnerAddressKind.Registered,
        AddressType.Office => PartnerAddressKind.Office,
        AddressType.Billing => PartnerAddressKind.Billing,
        AddressType.Shipping => PartnerAddressKind.Shipping,
        AddressType.RemitTo => PartnerAddressKind.RemitTo,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };
}
