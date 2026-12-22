using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;
using System.Text.RegularExpressions;

namespace ERP.MasterData.Domain.BusinessPartners;

public sealed record ContactPointData(
    ContactPointType Type,
    string Value,
    ContactPointUsage Usage,
    bool IsPreferred,
    DateOnly? ValidFrom,
    DateOnly? ValidTo);

public sealed partial class PartyContactPoint : Entity<Guid>
{
    public Guid BusinessPartnerId { get; private set; }
    public ContactPointType Type { get; private set; }
    public string Value { get; private set; } = null!;
    public ContactPointUsage Usage { get; private set; }
    public bool IsPreferred { get; internal set; }
    public DateOnly? ValidFrom { get; private set; }
    public DateOnly? ValidTo { get; private set; }

    private PartyContactPoint() { }

    private PartyContactPoint(Guid businessPartnerId, ContactPointData d) : base(GuidV7.New())
    {
        BusinessPartnerId = businessPartnerId;
        Apply(d);
    }

    internal static PartyContactPoint Create(Guid partnerId, ContactPointData d) => new(partnerId, d);

    internal void Update(ContactPointData d) => Apply(d);

    private void Apply(ContactPointData d)
    {
        Guard.DateRange(d.ValidFrom, d.ValidTo);
        Type = d.Type;
        Value = Normalize(d.Type, d.Value);
        Usage = d.Usage;
        IsPreferred = d.IsPreferred;
        ValidFrom = d.ValidFrom;
        ValidTo = d.ValidTo;
    }

    private static string Normalize(ContactPointType type, string? raw)
    {
        var v = raw?.Trim();
        if (string.IsNullOrEmpty(v)) throw MasterDataErrors.Required("Contact value");

        switch (type)
        {
            case ContactPointType.Email:
                v = v.ToLowerInvariant();
                if (v.Length > 254 || !EmailPattern().IsMatch(v)) throw MasterDataErrors.InvalidEmail();
                return v;

            case ContactPointType.Phone:
                var compact = Regex.Replace(v, @"[\s\-().]", "");
                if (!PhonePattern().IsMatch(compact)) throw MasterDataErrors.InvalidPhone();
                return compact;

            default:
                if (v.Length > 300 || !Uri.TryCreate(v, UriKind.Absolute, out var uri) ||
                    (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                    throw MasterDataErrors.InvalidWebsite();
                return v;
        }
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();

    [GeneratedRegex(@"^\+?[0-9]{6,15}$")]
    private static partial Regex PhonePattern();
}