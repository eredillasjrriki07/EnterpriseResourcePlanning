using MasterData.Application.Abstractions;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class BusinessPartnerRepository(MasterDataDbContext db)
    : Repository<BusinessPartner>(db), IBusinessPartnerRepository
{
    // Split: one query per collection. A single one would return every address times every contact.
    protected override IQueryable<BusinessPartner> Aggregates => Db.BusinessPartners
        .Include(p => p.Roles)
        .Include(p => p.CustomerProfile)
        .Include(p => p.SupplierProfile)
        .Include(p => p.Addresses)
        .Include(p => p.ContactPoints)
        .Include(p => p.Identifiers)
        .AsSplitQuery();

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        Db.BusinessPartners.AnyAsync(p => p.PartnerCode.Value == code, ct);

    public Task<bool> ExternalReferenceExistsAsync(string externalReference, CancellationToken ct) =>
        Db.BusinessPartners.AnyAsync(p => p.ExternalReference == externalReference, ct);

    public Task<bool> IdentifierExistsAsync(
        PartyIdentifierType type, string issuingCountry, string normalizedValue, Guid excludingPartnerId, CancellationToken ct) =>
        Db.Set<PartyIdentifier>().AnyAsync(
            i => i.Type == type &&
                 i.IssuingCountry == issuingCountry &&
                 i.NormalizedValue == normalizedValue &&
                 i.BusinessPartnerId != excludingPartnerId,
            ct);
}
