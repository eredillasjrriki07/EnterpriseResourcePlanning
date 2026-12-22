using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.BusinessPartners;

/// <summary>
/// A directed link between two partners. It is its own aggregate because it spans two partner aggregates.
/// Direction: From -> To. ContactFor: From is the contact person, To is the organization.
/// ParentOrganization: From is the child, To is the parent.
/// </summary>
public sealed class PartyRelationship : MasterDataAggregateRoot
{
    public Guid FromPartyId { get; private set; }
    public Guid ToPartyId { get; private set; }
    public RelationshipType RelationshipType { get; private set; }
    public DateOnly? ValidFrom { get; private set; }
    public DateOnly? ValidTo { get; private set; }

    private PartyRelationship() { }

    private PartyRelationship(Guid fromPartyId, Guid toPartyId, RelationshipType type, DateOnly? validFrom, DateOnly? validTo, DateTimeOffset now) : base(GuidV7.New(), now)
    {
        FromPartyId = fromPartyId;
        ToPartyId = toPartyId;
        RelationshipType = type;
        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    public static bool IsHierarchical(RelationshipType type) => type == RelationshipType.ParentOrganization;

    /// <param name="ancestorIdsOfTarget">
    /// Every ancestor of <paramref name="to"/> along ParentOrganization links, loaded by the handler.
    /// Only used for hierarchical types.
    /// </param>
    public static PartyRelationship Create(BusinessPartner from, BusinessPartner to, RelationshipType type, DateOnly? validFrom, DateOnly? validTo, IReadOnlyCollection<Guid> ancestorIdsOfTarget, IClock clock)
    {
        if (from.Id == to.Id) throw MasterDataErrors.RelationshipSelfReference();
        from.EnsureActive();
        to.EnsureActive();
        Guard.DateRange(validFrom, validTo);

        switch (type)
        {
            case RelationshipType.ContactFor when from.PartyType != PartyType.Person:
                throw MasterDataErrors.RelationshipContactMustBePerson();

            case RelationshipType.ParentOrganization:
                if (from.PartyType != PartyType.Organization || to.PartyType != PartyType.Organization)
                    throw MasterDataErrors.RelationshipParentMustBeOrganization();
                if (ancestorIdsOfTarget.Contains(from.Id)) throw MasterDataErrors.RelationshipCycle();
                break;
        }

        var now = clock.UtcNow;
        var rel = new PartyRelationship(from.Id, to.Id, type, validFrom, validTo, now);
        rel.Raise(new PartyRelationshipChanged(GuidV7.New(), now, rel.Id, from.Id, to.Id, type, ChangeKind.Created));
        return rel;
    }

    public void ChangeValidity(DateOnly? validFrom, DateOnly? validTo, IClock clock)
    {
        Guard.DateRange(validFrom, validTo);
        ValidFrom = validFrom;
        ValidTo = validTo;
        Touch(clock.UtcNow);
        Raise(new PartyRelationshipChanged(GuidV7.New(), clock.UtcNow, Id, FromPartyId, ToPartyId, RelationshipType, ChangeKind.Updated));
    }

    /// <summary>Called before the row is removed so the deletion is announced.</summary>
    public void MarkRemoved(IClock clock) =>
        Raise(new PartyRelationshipChanged(GuidV7.New(), clock.UtcNow, Id, FromPartyId, ToPartyId, RelationshipType, ChangeKind.Deleted));
}