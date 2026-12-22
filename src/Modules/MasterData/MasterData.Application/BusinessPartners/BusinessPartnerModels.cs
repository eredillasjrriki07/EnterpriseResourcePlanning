using MasterData.Application.Common;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;

namespace MasterData.Application.BusinessPartners;

// ---------- Parts of a partner ----------

public sealed record AddressInput(
    AddressType Type,
    string? Addressee,
    string Line1,
    string? Line2,
    string? Line3,
    string City,
    string? AdminArea,
    string? PostalCode,
    string CountryCode,
    string? DeliveryInstructions,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    bool IsDefault
)
{
    public AddressData ToData() => new(
        RequestGuard.Defined(Type, "type"), Addressee, Line1, Line2, Line3, City, AdminArea,
        PostalCode, CountryCode, DeliveryInstructions, ValidFrom, ValidTo, IsDefault);
}

public sealed record ContactPointInput(
    ContactPointType Type,
    string Value,
    ContactPointUsage Usage,
    bool IsPreferred,
    DateOnly? ValidFrom,
    DateOnly? ValidTo
)
{
    public ContactPointData ToData() => new(
        RequestGuard.Defined(Type, "type"), Value, RequestGuard.Defined(Usage, "usage"), IsPreferred, ValidFrom, ValidTo);
}

public sealed record IdentifierInput(
    PartyIdentifierType Type,
    string IssuingCountry,
    string Value,
    DateOnly? ValidFrom,
    DateOnly? ValidTo
)
{
    // The Domain compares the value before it validates it, so a missing one must not be null
    public IdentifierData ToData() => new(
        RequestGuard.Defined(Type, "type"), IssuingCountry, Value ?? string.Empty, ValidFrom, ValidTo);
}

// ---------- Requests ----------

public sealed record CreateBusinessPartnerRequest(
    PartyType PartyType,
    string LegalName,
    string? DisplayName,
    string? Notes,
    string? ExternalReference,
    IReadOnlyList<RoleType>? Roles,
    IReadOnlyList<AddressInput>? Addresses,
    IReadOnlyList<ContactPointInput>? ContactPoints,
    IReadOnlyList<IdentifierInput>? Identifiers,
    string? DuplicateOverrideReason // needed to create the partner in spite of possible duplicates
);

// When PartnerId is null, nothing was saved: show PossibleDuplicates, then cancel or send a reason.
public sealed record CreateBusinessPartnerResponse(
    Guid? PartnerId,
    string? PartnerCode,
    IReadOnlyList<DuplicateMatch> PossibleDuplicates
);

public sealed record UpdateBusinessPartnerRequest(
    string? PartnerCode,         // empty = keep the current code
    string LegalName,
    string? DisplayName,
    string? Notes,
    string? ExternalReference,
    string Version
);

public sealed record UpdateCustomerProfileRequest(
    Guid? DefaultBillToAddressId,
    Guid? DefaultShipToAddressId,
    string? Segment,
    string Version
);

public sealed record UpdateSupplierProfileRequest(
    Guid? DefaultRemitToAddressId,
    Guid? DefaultOrderAddressId,
    string? Classification,
    string Version
);

public sealed record UpdateAddressRequest(AddressInput Address, string Version);
public sealed record UpdateContactPointRequest(ContactPointInput ContactPoint, string Version);
public sealed record UpdateIdentifierRequest(IdentifierInput Identifier, string Version);

// ContactFor: From is the person, To the organization. ParentOrganization: From is the child, To the parent.
public sealed record CreateRelationshipRequest(
    Guid FromPartyId,
    Guid ToPartyId,
    RelationshipType Type,
    DateOnly? ValidFrom,
    DateOnly? ValidTo
);

public sealed record ChangeRelationshipValidityRequest(DateOnly? ValidFrom, DateOnly? ValidTo, string Version);
