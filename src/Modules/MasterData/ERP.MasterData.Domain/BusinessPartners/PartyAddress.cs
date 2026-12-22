using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using MasterData.Domain.Common;

namespace MasterData.Domain.BusinessPartners;

public sealed record AddressData(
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

public sealed class PartyAddress : Entity<Guid>
{
    public Guid BusinessPartnerId { get; private set; }
    public AddressType Type { get; private set; }
    public string? Addressee { get; private set; }
    public string Line1 { get; private set; } = null!;
    public string? Line2 { get; private set; }
    public string? Line3 { get; private set; }
    public string City { get; private set; } = null!;
    public string? AdminArea { get; private set; }
    public string? PostalCode { get; private set; }
    public string CountryCode { get; private set; } = null!;
    public string? DeliveryInstructions { get; private set; }
    public DateOnly? ValidFrom { get; private set; }
    public DateOnly? ValidTo { get; private set; }
    public bool IsDefault { get; internal set; }

    private PartyAddress() { }

    private PartyAddress(Guid businessPartnerId, AddressData d) : base(GuidV7.New())
    {
        BusinessPartnerId = businessPartnerId;
        Apply(d);
    }

    internal static PartyAddress Create(Guid partnerId, AddressData d) => new(partnerId, d);

    internal void Update(AddressData d) => Apply(d);

    private void Apply(AddressData d)
    {
        Guard.DateRange(d.ValidFrom, d.ValidTo);
        Type = d.Type;
        Addressee = Guard.OptionalText(d.Addressee, "Addressee", 200);
        Line1 = Guard.Text(d.Line1, "Address line 1", 200);
        Line2 = Guard.OptionalText(d.Line2, "Address line 2", 200);
        Line3 = Guard.OptionalText(d.Line3, "Address line 3", 200);
        City = Guard.Text(d.City, "City", 100);
        AdminArea = Guard.OptionalText(d.AdminArea, "State or province", 100);
        PostalCode = Guard.OptionalText(d.PostalCode, "Postal code", 20);
        CountryCode = Guard.CountryCode(d.CountryCode);
        DeliveryInstructions = Guard.OptionalText(d.DeliveryInstructions, "Delivery instructions", 500);
        ValidFrom = d.ValidFrom;
        ValidTo = d.ValidTo;
        IsDefault = d.IsDefault;
    }
}