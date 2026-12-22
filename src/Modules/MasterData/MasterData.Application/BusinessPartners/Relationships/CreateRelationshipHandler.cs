using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.BusinessPartners;

namespace MasterData.Application.BusinessPartners.Relationships;

public sealed class CreateRelationshipHandler(
    IPartyRelationshipRepository relationships,
    IBusinessPartnerRepository partners,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task<CreatedResponse> HandleAsync(CreateRelationshipRequest input, CancellationToken ct)
    {
        var type = RequestGuard.Defined(input.Type, "type");

        var from = await partners.GetByIdAsync(input.FromPartyId, ct) ?? throw ApplicationErrors.PartnerNotFound();
        var to = await partners.GetByIdAsync(input.ToPartyId, ct) ?? throw ApplicationErrors.PartnerNotFound();

        if (await relationships.ExistsAsync(from.Id, to.Id, type, ct))
            throw ApplicationErrors.RelationshipExists();

        var ancestors = PartyRelationship.IsHierarchical(type)
            ? await relationships.GetAncestorIdsAsync(to.Id, ct)
            : [];

        var relationship = PartyRelationship.Create(from, to, type, input.ValidFrom, input.ValidTo, ancestors, clock);

        relationships.Add(relationship);
        await uow.SaveChangesAsync(ct);

        return new CreatedResponse(relationship.Id);
    }
}
