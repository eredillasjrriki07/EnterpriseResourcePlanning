using MasterData.Application.Abstractions;
using MasterData.Application.BusinessPartners;
using MasterData.Application.Common;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace MasterData.Infrastructure.Persistence.Queries;

public sealed class BusinessPartnerQueries(MasterDataDbContext db) : IBusinessPartnerQueries
{
    public Task<PagedResult<BusinessPartnerListItem>> SearchAsync(BusinessPartnerSearch search, CancellationToken ct) =>
        Order(Filter(db.BusinessPartners.AsNoTracking(), search), search)
            .ThenBy(p => p.Id)   // a stable order, so paging never repeats or skips a row
            .ToPageAsync(
                search.Page,
                p => new BusinessPartnerListItem(
                    p.Id,
                    p.PartnerCode.Value,
                    p.LegalName,
                    p.DisplayName,
                    p.PartyType,
                    p.Status,
                    p.Roles.Where(r => r.Status == RoleStatus.Enabled).OrderBy(r => r.RoleType).Select(r => r.RoleType).ToList(),
                    p.UpdatedAt),
                ct);

    public async Task<BusinessPartnerDetails?> GetAsync(Guid id, CancellationToken ct)
    {
        var row = await db.BusinessPartners
            .AsNoTracking()
            .Include(p => p.Roles)
            .Include(p => p.CustomerProfile)
            .Include(p => p.SupplierProfile)
            .Include(p => p.Addresses)
            .Include(p => p.ContactPoints)
            .Include(p => p.Identifiers)
            .AsSplitQuery()
            .Where(p => p.Id == id)
            .Select(p => new { Partner = p, Version = EF.Property<uint>(p, "xmin") })
            .FirstOrDefaultAsync(ct);

        if (row is null)
            return null;

        // Both directions: this partner's own contacts, and the organizations it is a contact for
        var relationships = await db.PartyRelationships
            .AsNoTracking()
            .Where(r => r.FromPartyId == id || r.ToPartyId == id)
            .OrderBy(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .Select(r => new RelationshipDetails(
                r.Id,
                r.RelationshipType,
                r.FromPartyId,
                db.BusinessPartners.Where(p => p.Id == r.FromPartyId).Select(p => p.DisplayName).First(),
                r.ToPartyId,
                db.BusinessPartners.Where(p => p.Id == r.ToPartyId).Select(p => p.DisplayName).First(),
                r.ValidFrom,
                r.ValidTo,
                EF.Property<uint>(r, "xmin").ToString()))
            .ToListAsync(ct);

        return ToDetails(row.Partner, relationships, row.Version);
    }

    // Not limited to a number of rows: a cut-off could drop the one real duplicate
    public async Task<IReadOnlyList<DuplicateSource>> FindPossibleDuplicatesAsync(DuplicateProbe probe, CancellationToken ct)
    {
        var contactValues = probe.ContactValues;
        var identifierValues = probe.IdentifierValues;

        // Any whole word of the name. \m and \M are PostgreSQL's start and end of a word.
        // The words are only letters and digits. With no words, this pattern matches nothing.
        var hasWords = probe.NameWords.Count > 0;
        var anyWord = $@"\m({string.Join('|', probe.NameWords)})\M";

        return await db.BusinessPartners
            .AsNoTracking()
            .Where(p =>
                hasWords && (Regex.IsMatch(p.LegalName, anyWord, RegexOptions.IgnoreCase) ||
                             Regex.IsMatch(p.DisplayName, anyWord, RegexOptions.IgnoreCase)) ||
                p.ContactPoints.Any(c => contactValues.Contains(c.Value)) ||
                p.Identifiers.Any(i => identifierValues.Contains(i.NormalizedValue)))
            .OrderBy(p => p.Id)
            .AsSplitQuery()
            .Select(p => new DuplicateSource(
                p.Id,
                p.PartnerCode.Value,
                p.LegalName,
                p.DisplayName,
                p.ContactPoints.Select(c => c.Value).ToList(),
                p.Identifiers.Select(i => i.NormalizedValue).ToList()))
            .ToListAsync(ct);
    }

    // ---------- Helpers ----------

    private static IQueryable<BusinessPartner> Filter(IQueryable<BusinessPartner> query, BusinessPartnerSearch search)
    {
        if (search.Text is { } text)
        {
            var pattern = text.ToContainsPattern();

            query = query.Where(p =>
                EF.Functions.ILike(p.PartnerCode.Value, pattern, "\\") ||
                EF.Functions.ILike(p.LegalName, pattern, "\\") ||
                EF.Functions.ILike(p.DisplayName, pattern, "\\"));
        }

        if (search.Role is { } role)
            query = query.Where(p => p.Roles.Any(r => r.RoleType == role && r.Status == RoleStatus.Enabled));

        if (search.Status is { } status)
            query = query.Where(p => p.Status == status);

        if (search.PartyType is { } partyType)
            query = query.Where(p => p.PartyType == partyType);

        if (search.CountryCode is { } country)
            query = query.Where(p => p.Addresses.Any(a => a.CountryCode == country));

        // The whole value, in any case
        if (search.Classification is { } classification)
        {
            var exact = QueryExtensions.EscapeLike(classification);

            query = query.Where(p =>
                EF.Functions.ILike(p.CustomerProfile!.Segment!, exact, "\\") ||
                EF.Functions.ILike(p.SupplierProfile!.Classification!, exact, "\\"));
        }

        if (search.NormalizedIdentifier is { } identifier)
            query = query.Where(p => p.Identifiers.Any(i => i.NormalizedValue == identifier));

        // PostgreSQL only accepts times in UTC, and the caller may send another offset
        if (search.UpdatedFrom?.ToUniversalTime() is { } from)
            query = query.Where(p => p.UpdatedAt >= from);

        if (search.UpdatedTo?.ToUniversalTime() is { } to)
            query = query.Where(p => p.UpdatedAt <= to);

        return query;
    }

    private static IOrderedQueryable<BusinessPartner> Order(IQueryable<BusinessPartner> query, BusinessPartnerSearch search) =>
        search.SortBy switch
        {
            BusinessPartnerSortField.PartnerCode => query.SortBy(p => p.PartnerCode.Value, search.Descending),
            BusinessPartnerSortField.CreatedAt => query.SortBy(p => p.CreatedAt, search.Descending),
            BusinessPartnerSortField.UpdatedAt => query.SortBy(p => p.UpdatedAt, search.Descending),
            _ => query.SortBy(p => p.DisplayName, search.Descending)
        };

    private static BusinessPartnerDetails ToDetails(
        BusinessPartner partner, IReadOnlyList<RelationshipDetails> relationships, uint version) => new(
        partner.Id,
        partner.PartnerCode.Value,
        partner.PartyType,
        partner.LegalName,
        partner.DisplayName,
        partner.Status,
        partner.Notes,
        partner.ExternalReference,
        partner.Roles
            .OrderBy(r => r.RoleType)
            .Select(r => new PartnerRoleDetails(r.RoleType, r.Status, r.ActivatedAt, r.DeactivatedAt))
            .ToList(),
        partner.CustomerProfile is { } customer
            ? new CustomerProfileDetails(customer.DefaultBillToAddressId, customer.DefaultShipToAddressId, customer.Segment)
            : null,
        partner.SupplierProfile is { } supplier
            ? new SupplierProfileDetails(supplier.DefaultRemitToAddressId, supplier.DefaultOrderAddressId, supplier.Classification)
            : null,
        partner.Addresses
            .OrderBy(a => a.Type)
            .ThenByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .Select(a => new AddressDetails(
                a.Id, a.Type, a.Addressee, a.Line1, a.Line2, a.Line3, a.City, a.AdminArea, a.PostalCode,
                a.CountryCode, a.DeliveryInstructions, a.ValidFrom, a.ValidTo, a.IsDefault))
            .ToList(),
        partner.ContactPoints
            .OrderBy(c => c.Type)
            .ThenByDescending(c => c.IsPreferred)
            .ThenBy(c => c.Id)
            .Select(c => new ContactPointDetails(c.Id, c.Type, c.Value, c.Usage, c.IsPreferred, c.ValidFrom, c.ValidTo))
            .ToList(),
        partner.Identifiers
            .OrderBy(i => i.Type)
            .ThenBy(i => i.Id)
            .Select(i => new IdentifierDetails(i.Id, i.Type, i.IssuingCountry, i.DisplayValue, i.ValidFrom, i.ValidTo))
            .ToList(),
        relationships,
        partner.CreatedAt,
        partner.CreatedBy,
        partner.UpdatedAt,
        partner.UpdatedBy,
        version.ToString());
}
