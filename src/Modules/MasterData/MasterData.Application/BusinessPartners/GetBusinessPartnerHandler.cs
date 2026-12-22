using Identity.Contracts;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.Permissions;

namespace MasterData.Application.BusinessPartners;

public sealed class GetBusinessPartnerHandler(IBusinessPartnerQueries queries, ICurrentActor actor)
{
    // Sections the caller may not see come back empty (spec 5.2)
    public async Task<BusinessPartnerDetails> HandleAsync(Guid id, CancellationToken ct)
    {
        var partner = await queries.GetAsync(id, ct) ?? throw ApplicationErrors.PartnerNotFound();

        var seesContacts = actor.Has(MasterDataPermissions.ContactsView);

        return partner with
        {
            CustomerProfile = actor.Has(MasterDataPermissions.CustomersView) ? partner.CustomerProfile : null,
            SupplierProfile = actor.Has(MasterDataPermissions.SuppliersView) ? partner.SupplierProfile : null,
            Addresses = actor.Has(MasterDataPermissions.AddressesView) ? partner.Addresses : [],
            ContactPoints = seesContacts ? partner.ContactPoints : [],
            Relationships = seesContacts ? partner.Relationships : [],
            Identifiers = actor.Has(MasterDataPermissions.BusinessPartnersUpdate)
                ? partner.Identifiers
                : partner.Identifiers.Select(i => i with { Value = Mask(i.Value) }).ToList()
        };
    }

    // "123-456-789" becomes "*******-789". Short values are hidden completely.
    private static string Mask(string value)
    {
        const int visible = 4;
        return value.Length <= visible * 2
            ? new string('*', value.Length)
            : new string('*', value.Length - visible) + value[^visible..];
    }
}
