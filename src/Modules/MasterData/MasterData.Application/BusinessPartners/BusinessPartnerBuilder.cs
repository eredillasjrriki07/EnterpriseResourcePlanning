using ERP.SharedKernel.Time;
using Identity.Contracts;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Options;
using MasterData.Contracts.Permissions;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;
using Microsoft.Extensions.Options;

namespace MasterData.Application.BusinessPartners;

// Builds a complete, checked partner without saving it. Shared by CreateBusinessPartnerHandler and the import.
public sealed class BusinessPartnerBuilder(
    IBusinessPartnerRepository partners,
    IOptions<PartnerIdentifierOptions> identifierOptions,
    ICurrentActor actor,
    IClock clock
)
{
    public async Task<BusinessPartner> BuildAsync(CreateBusinessPartnerRequest input, PartnerCode code, CancellationToken ct)
    {
        EnsureAllowed(input);

        var partner = BusinessPartner.Create(
            code,
            RequestGuard.Defined(input.PartyType, "partyType"),
            input.LegalName,
            input.DisplayName,
            input.Notes,
            input.ExternalReference,
            clock
        );

        foreach (var role in (input.Roles ?? []).Distinct())
            partner.AddRole(RequestGuard.Defined(role, "roles"), clock);

        foreach (var address in input.Addresses ?? [])
            partner.AddAddress(address.ToData(), clock);

        foreach (var contactPoint in input.ContactPoints ?? [])
            partner.AddContactPoint(contactPoint.ToData(), clock);

        foreach (var identifier in input.Identifiers ?? [])
            partner.AddIdentifier(identifier.ToData(), clock);

        await EnsureIdentifiersFreeAsync(partner, ct);

        return partner;
    }

    // Only the identifiers that a configured rule makes unique. The others just count as duplicate hints.
    public async Task EnsureIdentifiersFreeAsync(BusinessPartner partner, CancellationToken ct)
    {
        foreach (var identifier in UniqueIdentifiers(partner))
            if (await partners.IdentifierExistsAsync(
                    identifier.Type, identifier.IssuingCountry, identifier.NormalizedValue, partner.Id, ct))
                throw ApplicationErrors.PartnerIdentifierTaken();
    }

    public IEnumerable<PartyIdentifier> UniqueIdentifiers(BusinessPartner partner) =>
        partner.Identifiers.Where(identifierOptions.Value.MustBeUnique);

    // Creating a partner must not be a way around the permissions of its sections
    private void EnsureAllowed(CreateBusinessPartnerRequest input)
    {
        if (input.Roles?.Contains(RoleType.Customer) == true) actor.Require(MasterDataPermissions.CustomersCreate);
        if (input.Roles?.Contains(RoleType.Supplier) == true) actor.Require(MasterDataPermissions.SuppliersCreate);
        if (input.Addresses is { Count: > 0 }) actor.Require(MasterDataPermissions.AddressesCreate);
        if (input.ContactPoints is { Count: > 0 }) actor.Require(MasterDataPermissions.ContactsCreate);
    }
}
