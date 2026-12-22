namespace MasterData.Contracts.Directories;

public sealed record BusinessPartnerSummary(
    Guid Id,
    string Code,
    string DisplayName,
    PartnerKind Kind,
    bool IsActive,
    IReadOnlyCollection<PartnerRoleKind> EnabledRoles
)
{
    // New transactions need an active partner AND the enabled role (spec 6.3)
    public bool CanActAs(PartnerRoleKind role) => IsActive && EnabledRoles.Contains(role);
}

public sealed record PartnerAddress(
    Guid Id,
    PartnerAddressKind Kind,
    string? Addressee,
    string Line1,
    string? Line2,
    string? Line3,
    string City,
    string? AdminArea,
    string? PostalCode,
    string CountryCode,
    string? DeliveryInstructions,
    bool IsDefault
);

// Read-only. Inactive partners still resolve, so old documents keep working.
public interface IBusinessPartnerDirectory
{
    Task<BusinessPartnerSummary?> GetAsync(Guid partnerId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, BusinessPartnerSummary>> GetManyAsync(IEnumerable<Guid> partnerIds, CancellationToken ct);

    // The addresses valid on that date, to pick a ship-to or bill-to
    Task<IReadOnlyList<PartnerAddress>> GetAddressesAsync(Guid partnerId, DateOnly asOf, CancellationToken ct);
}
