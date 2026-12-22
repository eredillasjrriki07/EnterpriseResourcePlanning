using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using MasterData.Domain.Common;

namespace MasterData.Domain.BusinessPartners;

public sealed record IdentifierData(
    PartyIdentifierType Type,
    string IssuingCountry,
    string Value,
    DateOnly? ValidFrom,
    DateOnly? ValidTo
);

/// <summary>
/// Stores both the display value (as typed) and the normalized value used for duplicate checks.
/// Cross-partner uniqueness is only enforced for configured types/jurisdictions, in Application.
/// </summary>
public sealed class PartyIdentifier : Entity<Guid>
{
    public Guid BusinessPartnerId { get; private set; }
    public PartyIdentifierType Type { get; private set; }
    public string IssuingCountry { get; private set; } = null!;
    public string NormalizedValue { get; private set; } = null!;
    public string DisplayValue { get; private set; } = null!;
    public DateOnly? ValidFrom { get; private set; }
    public DateOnly? ValidTo { get; private set; }

    private PartyIdentifier() { }

    private PartyIdentifier(Guid businessPartnerId, IdentifierData d) : base(GuidV7.New())
    {
        BusinessPartnerId = businessPartnerId;
        Apply(d);
    }

    public static string Normalize(string raw) =>
        new(raw.Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());

    internal static PartyIdentifier Create(Guid partnerId, IdentifierData d) => new(partnerId, d);

    internal void Update(IdentifierData d) => Apply(d);

    internal bool Matches(IdentifierData d) =>
        Type == d.Type &&
        IssuingCountry == Guard.CountryCode(d.IssuingCountry) &&
        NormalizedValue == Normalize(d.Value);

    private void Apply(IdentifierData d)
    {
        Guard.DateRange(d.ValidFrom, d.ValidTo);
        var display = Guard.Text(d.Value, "Identifier", 60);
        var normalized = Normalize(display);
        if (normalized.Length == 0) throw Errors.MasterDataErrors.Required("Identifier");

        Type = d.Type;
        IssuingCountry = Guard.CountryCode(d.IssuingCountry);
        DisplayValue = display;
        NormalizedValue = normalized;
        ValidFrom = d.ValidFrom;
        ValidTo = d.ValidTo;
    }
}