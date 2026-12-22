using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.BusinessPartners;

public enum BusinessPartnerSortField { PartnerCode, DisplayName, CreatedAt, UpdatedAt }

// The customer and supplier lists are this same search, with Role set by the endpoint
public sealed record SearchBusinessPartnersRequest(
    string? Text,                // code, legal name or display name
    RoleType? Role,              // partners with this role enabled
    PartyStatus? Status,
    PartyType? PartyType,
    string? CountryCode,
    string? Classification,      // customer segment or supplier classification
    string? Identifier,          // an exact tax or registration number
    DateTimeOffset? UpdatedFrom,
    DateTimeOffset? UpdatedTo,
    string? SortBy,
    bool Descending,
    int? Page,
    int? Size
);

public sealed record BusinessPartnerSearch(
    string? Text,
    RoleType? Role,
    PartyStatus? Status,
    PartyType? PartyType,
    string? CountryCode,
    string? Classification,
    string? NormalizedIdentifier,
    DateTimeOffset? UpdatedFrom,
    DateTimeOffset? UpdatedTo,
    BusinessPartnerSortField SortBy,
    bool Descending,
    PageRequest Page
);

public sealed record BusinessPartnerListItem(
    Guid Id,
    string PartnerCode,
    string LegalName,
    string DisplayName,
    PartyType PartyType,
    PartyStatus Status,
    IReadOnlyList<RoleType> EnabledRoles,
    DateTimeOffset UpdatedAt
);

public sealed record BusinessPartnerDetails(
    Guid Id,
    string PartnerCode,
    PartyType PartyType,
    string LegalName,
    string DisplayName,
    PartyStatus Status,
    string? Notes,
    string? ExternalReference,
    IReadOnlyList<PartnerRoleDetails> Roles,
    CustomerProfileDetails? CustomerProfile,
    SupplierProfileDetails? SupplierProfile,
    IReadOnlyList<AddressDetails> Addresses,
    IReadOnlyList<ContactPointDetails> ContactPoints,
    IReadOnlyList<IdentifierDetails> Identifiers,
    IReadOnlyList<RelationshipDetails> Relationships,
    DateTimeOffset CreatedAt,
    Guid? CreatedBy,
    DateTimeOffset UpdatedAt,
    Guid? UpdatedBy,
    string Version               // send this back in every update of the partner
);

public sealed record PartnerRoleDetails(RoleType RoleType, RoleStatus Status, DateTimeOffset ActivatedAt, DateTimeOffset? DeactivatedAt);
public sealed record CustomerProfileDetails(Guid? DefaultBillToAddressId, Guid? DefaultShipToAddressId, string? Segment);
public sealed record SupplierProfileDetails(Guid? DefaultRemitToAddressId, Guid? DefaultOrderAddressId, string? Classification);

public sealed record AddressDetails(
    Guid Id,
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
);

public sealed record ContactPointDetails(
    Guid Id,
    ContactPointType Type,
    string Value,
    ContactPointUsage Usage,
    bool IsPreferred,
    DateOnly? ValidFrom,
    DateOnly? ValidTo
);

public sealed record IdentifierDetails(
    Guid Id,
    PartyIdentifierType Type,
    string IssuingCountry,
    string Value,                // masked unless the caller may edit partners
    DateOnly? ValidFrom,
    DateOnly? ValidTo
);

public sealed record RelationshipDetails(
    Guid Id,
    RelationshipType Type,
    Guid FromPartyId,
    string FromPartyName,
    Guid ToPartyId,
    string ToPartyName,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    string Version               // the relationship's own version
);

// ---------- Duplicates ----------

public sealed record DuplicateProbe(
    IReadOnlyList<string> NameWords,            // upper case, without INC, LTD...
    IReadOnlyList<string> ContactValues,        // emails and phones, normalized
    IReadOnlyList<string> IdentifierValues      // normalized
);

public sealed record DuplicateSource(
    Guid Id,
    string PartnerCode,
    string LegalName,
    string DisplayName,
    IReadOnlyList<string> ContactValues,
    IReadOnlyList<string> IdentifierValues
);

public sealed record DuplicateMatch(Guid Id, string PartnerCode, string DisplayName, int Score, IReadOnlyList<string> MatchedOn);
